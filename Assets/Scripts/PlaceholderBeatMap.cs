using UnityEngine;

public class PlaceholderBeatMap : MonoBehaviour
{
    public RhythmManager rhythmManager;

    void Awake()
    {
        BeatMap map = new BeatMap();
        map.bpm = 120f;
        map.offset = 1f;
        map.obstacles = new System.Collections.Generic.List<ObstacleData>();

        for (int i = 1; i <= 16; i++)
        {
            map.obstacles.Add(new ObstacleData
            {
                beat = i,
                lane = Random.Range(0, 4)
            });
        }

        rhythmManager.beatMap = map;
    }
}