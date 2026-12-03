using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Melanchall.DryWetMidi.Core;
using Melanchall.DryWetMidi.Interaction;

public class MidiObstacleMapper : MonoBehaviour
{
    public string midiFileName;
    public ObstacleSpawner spawner;
    public AudioSource musicSource;
    public AudioClip musicClip;

    [Header("Timing")]
    [Tooltip("The Z position where the player sits / where notes should land on the beat.")]
    public float playerHitZ = -3f;
    [Tooltip("Auto-computed at runtime from spawn distance ÷ obstacle speed. Leave checked.")]
    public bool autoCalculateTravelTime = true;
    [Tooltip("Extra silent count-in (seconds) before the first note, on top of travel time.")]
    public float leadIn = 1f;
    [Tooltip("Shifts all notes EARLIER (seconds) to compensate for audio latency. Increase if notes feel late.")]
    public float audioOffset = 0.12f;

    [Header("Density Control")]
    [Tooltip("Minimum time (seconds) between two obstacles in the SAME lane.")]
    public float minLaneGap = 0.25f;
    [Tooltip("Minimum time (seconds) between ANY two obstacles overall. Prevents clustered walls.")]
    public float minGlobalGap = 0.08f;
    [Tooltip("Snap note times to this beat fraction. 0.25 = sixteenth notes, 0.5 = eighth, 1 = quarter. 0 = no snapping.")]
    public float beatSnap = 0.25f;

    private List<(double time, int lane)> spawnEvents = new List<(double, int)>();
    private int nextEvent = 0;
    private double dspStart;        // dspTime at which the obstacle clock = 0
    private bool started = false;
    private bool musicPlayed = false;
    private double travelTime;      // real seconds from spawn to player

    void Start()
    {
        CalculateTravelTime();
        LoadMidi();
        StartSequence();
    }

    void CalculateTravelTime()
    {
        if (autoCalculateTravelTime &&
            spawner != null &&
            spawner.laneSpawnPoints != null &&
            spawner.laneSpawnPoints.Length > 0 &&
            spawner.laneSpawnPoints[0] != null &&
            spawner.obstacleSpeed > 0f)
        {
            float spawnZ = spawner.laneSpawnPoints[0].position.z;
            float distance = spawnZ - playerHitZ;
            travelTime = distance / spawner.obstacleSpeed;
            Debug.Log($"Auto travel time: {travelTime:F3}s  (spawnZ {spawnZ} - playerZ {playerHitZ}) / speed {spawner.obstacleSpeed}");
        }
        else
        {
            travelTime = spawner.travelTime; // fall back to the manual value
            Debug.Log("Using manual travel time: " + travelTime);
        }
    }

    void LoadMidi()
    {
        try
        {
            string folder = Application.streamingAssetsPath;
            string path = Path.Combine(folder, midiFileName);
            Debug.Log("Trying to read: " + path);

            byte[] midiBytes = File.ReadAllBytes(path);
            var midiFile = MidiFile.Read(new MemoryStream(midiBytes));
            var tempoMap = midiFile.GetTempoMap();

            // --- Gather all notes with time + pitch ---
            var notes = midiFile.GetNotes();
            var rawEvents = new List<(double time, int pitch)>();
            foreach (var note in notes)
            {
                double timeSeconds = note.TimeAs<MetricTimeSpan>(tempoMap).TotalSeconds;
                rawEvents.Add((timeSeconds, note.NoteNumber));
            }

            if (rawEvents.Count == 0)
            {
                Debug.LogWarning("No notes found in MIDI.");
                return;
            }

            // --- Beat snapping ---
            double bpm = 120.0; // sensible default
            var tempoChanges = tempoMap.GetTempoChanges().ToList();
            if (tempoChanges.Count > 0)
                bpm = tempoChanges[0].Value.BeatsPerMinute;
            double secondsPerBeat = 60.0 / bpm;
            Debug.Log("Detected BPM: " + bpm);

            if (beatSnap > 0f)
            {
                double snapInterval = secondsPerBeat * beatSnap;
                for (int i = 0; i < rawEvents.Count; i++)
                {
                    double snapped = System.Math.Round(rawEvents[i].time / snapInterval) * snapInterval;
                    rawEvents[i] = (snapped, rawEvents[i].pitch);
                }
            }

            rawEvents.Sort((a, b) => a.time.CompareTo(b.time));

            // --- Range-based lane mapping (equal pitch width) ---
            // Split the actual pitch span of the song into 4 equal semitone bands,
            // so a low note is always lane 0 and a high note is always lane 3.
            int minPitch = rawEvents.Min(e => e.pitch);
            int maxPitch = rawEvents.Max(e => e.pitch);
            float bandWidth = Mathf.Max(1, (maxPitch - minPitch)) / 4f;
            Debug.Log($"Pitch range {minPitch}-{maxPitch}, band width {bandWidth:F1} semitones per lane");

            // --- Build spawn list with density limits ---
            double[] lastTimePerLane = { -999, -999, -999, -999 };
            double lastGlobalTime = -999;

            foreach (var e in rawEvents)
            {
                int lane = PitchToLane(e.pitch, minPitch, bandWidth);

                // Global declustering: skip notes too close to the previous one overall.
                if (e.time - lastGlobalTime < minGlobalGap)
                    continue;

                // Per-lane declustering: skip if this lane fired too recently.
                if (e.time - lastTimePerLane[lane] < minLaneGap)
                {
                    // Try to shift to a neighbouring lane that's free, so we keep
                    // the note but spread it out instead of dropping it.
                    int alt = FindFreeLane(lane, e.time, lastTimePerLane);
                    if (alt == -1) continue; // all lanes busy, drop it
                    lane = alt;
                }

                spawnEvents.Add((e.time, lane));
                lastTimePerLane[lane] = e.time;
                lastGlobalTime = e.time;
            }

            spawnEvents.Sort((a, b) => a.time.CompareTo(b.time));
            Debug.Log("MIDI loaded successfully — " + spawnEvents.Count + " events after declustering (from " + rawEvents.Count + " notes)");
        }
        catch (System.Exception e)
        {
            Debug.LogError("Failed to load MIDI: " + e.Message);
        }
    }

    int PitchToLane(int pitch, int minPitch, float bandWidth)
    {
        int lane = Mathf.FloorToInt((pitch - minPitch) / bandWidth);
        return Mathf.Clamp(lane, 0, 3);
    }

    int FindFreeLane(int preferred, double time, double[] lastTimePerLane)
    {
        // Check immediate neighbours first, then any lane.
        int[] order = { preferred - 1, preferred + 1, preferred - 2, preferred + 2 };
        foreach (int l in order)
        {
            if (l < 0 || l > 3) continue;
            if (time - lastTimePerLane[l] >= minLaneGap)
                return l;
        }
        return -1;
    }

    void StartSequence()
    {
        // The obstacle clock starts now. A note at song time t spawns at
        // clock (leadIn + t) and arrives at the player travelTime later, at
        // clock (leadIn + travelTime + t). The music starts at song time 0,
        // i.e. clock (leadIn + travelTime) — so the first note lands exactly
        // as the first beat sounds. No gap.
        dspStart = AudioSettings.dspTime;
        started = true;
        Debug.Log($"Sequence started. Music will begin in {leadIn + travelTime:F2}s (leadIn {leadIn} + travel {travelTime:F2}).");
    }

    void Update()
    {
        if (!started) return;

        double clock = AudioSettings.dspTime - dspStart;
        double musicOffset = leadIn + travelTime;

        // Start the music once, exactly when beat 0 should sound.
        if (!musicPlayed && clock >= musicOffset)
        {
            musicSource.clip = musicClip;
            musicSource.Play();
            musicPlayed = true;
        }

        // Spawn obstacles: note t spawns at clock (leadIn + t), shifted earlier
        // by audioOffset to compensate for audio output latency.
        while (nextEvent < spawnEvents.Count)
        {
            var evt = spawnEvents[nextEvent];
            double spawnClock = leadIn + evt.time - audioOffset;
            if (clock >= spawnClock)
            {
                spawner.SpawnObstacle(evt.lane);
                nextEvent++;
            }
            else break;
        }
    }
}