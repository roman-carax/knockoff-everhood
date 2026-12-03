using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class ObstacleData
{
    public float beat;
    public int lane;
}

[System.Serializable]
public class BeatMap
{
    public float bpm;
    public float offset;
    public List<ObstacleData> obstacles;
}

public class RhythmManager : MonoBehaviour
{
    public AudioSource audioSource;
    public ObstacleSpawner spawner;
    public BeatMap beatMap = new BeatMap();
    public float travelTime = 2f;

    private float secPerBeat;
    private float songStartDspTime;
    private int nextObstacleIndex = 0;
    private bool songStarted = false;

    void Start()
    {
        if (beatMap == null || beatMap.obstacles == null) return;
        secPerBeat = 60f / beatMap.bpm;
        StartCoroutine(StartSong());
    }

    IEnumerator StartSong()
    {
        yield return new WaitForSeconds(beatMap.offset);
        songStartDspTime = (float)AudioSettings.dspTime;
        if (audioSource != null) audioSource.Play();
        songStarted = true;
    }

    void Update()
    {
        if (!songStarted || beatMap == null || beatMap.obstacles == null) return;

        float songTime = (float)(AudioSettings.dspTime - songStartDspTime);

        while (nextObstacleIndex < beatMap.obstacles.Count)
        {
            ObstacleData next = beatMap.obstacles[nextObstacleIndex];
            float beatHitTime = next.beat * secPerBeat;

            if (songTime >= beatHitTime - travelTime)
            {
                spawner.SpawnObstacle(next.lane);
                nextObstacleIndex++;
            }
            else break;
        }
    }

    public float GetCurrentBeat()
    {
        if (!songStarted) return 0f;
        float songTime = (float)(AudioSettings.dspTime - songStartDspTime);
        return songTime / secPerBeat;
    }
}