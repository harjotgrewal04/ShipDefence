using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Text;
using TMPro;
using System.Globalization;

public class EnemyMovementReport : MonoBehaviour
{
   [SerializeField] private TMP_InputField enemyIdInput;
   [SerializeField] private TMP_Text searchResult;

   private class PositionSample {
    public float Time;
    public Vector2 Position;
   }

   private class EnemyTrack {
    public int Id;
    public Transform Ship;
    public float Distance;
    public readonly List<PositionSample> Samples = new List<PositionSample>();
   }

   private readonly List<EnemyTrack> tracks = new List<EnemyTrack>();
   private float waveStartTime;
   private float nextSampleTime;
   private bool recording;

   public void BeginWave()
   {
    tracks.Clear();
    waveStartTime = Time.time;
    nextSampleTime = Time.time;
    recording = true; 
    searchResult.text = " ";
   }

   public void RegisterEnemy(Transform ship) {
    EnemyTrack track = new EnemyTrack {Id = tracks.Count + 1, Ship = ship};
    tracks.Add(track);
    RecordPosition(track);
   }

   private void LateUpdate() {
    if (!recording || Time.time < nextSampleTime){
        return;
    }

    foreach (EnemyTrack track in tracks) {
        if (track.Ship != null) {
            RecordPosition(track);
        }
    }

    nextSampleTime = Time.time + 0.25f; 
   }

   private void RecordPosition(EnemyTrack track) {
    Vector2 position = track.Ship.position;
    int sampleCount = track.Samples.Count;

    if (sampleCount > 0) {
        Vector2 previous = track.Samples[sampleCount - 1].Position;
        track.Distance += Vector2.Distance(previous,position);
    }
    track.Samples.Add(new PositionSample{Time=Time.time - waveStartTime,Position=position});
   }

   public void SearchEnemy() {
    if (!int.TryParse(enemyIdInput.text,out int id)) {
        searchResult.text = "Enter a ship ID, such as 1.";
        return; 
    }

    foreach (EnemyTrack track in tracks) {
        if (track.Id != id) {
            continue;
        }

        Vector2 start = track.Samples[0].Position;
        Vector2 last = track.Samples[track.Samples.Count - 1].Position;

        searchResult.text = $"Ship {id} | Distance: {track.Distance:F1}\n" + 
                            $"Start: ({start.x:F1}, {start.y:F1})\n" +
                            $"Last recorded: ({last.x:F1}, {last.y:F1})";
        
        return;
    }
    searchResult.text = $"Ship {id} was not found in this wave.";
   }

   public void FinishWave(int wave) {
    recording = false;

    for (int i = 1; i< tracks.Count; i++) {
        EnemyTrack track = tracks[i];
        int j = i - 1;

        while (j >= 0 && tracks[j].Distance < track.Distance) {

            tracks[j+1] = tracks[j];
            j--;

        }

        tracks[j+1] = track;
    }

    StringBuilder csv = new StringBuilder();
    csv.AppendLine("Wave,Rank,EnemyId,Distance,TimeSeconds,X,Y");

    for (int i = 0;i<tracks.Count; i++) {
        EnemyTrack track = tracks[i];

        foreach (PositionSample sample in track.Samples) {
            csv.AppendLine(string.Format(CultureInfo.InvariantCulture,"{0},{1},{2},{3:F2},{4:F2},{5:F2},{6:F2}",wave,i+1,track.Id,
            track.Distance,sample.Time,sample.Position.x,sample.Position.y));
        }
    }

    string path = Path.Combine(Application.persistentDataPath, $"ShipDefence_Wave_{wave}.csv");

    try {
        File.WriteAllText(path,csv.ToString());
        Debug.Log($"Movement report saved to {path}");
    }
    catch (IOException exception) {
        Debug.LogError($"Could not save movement report: {exception.Message}");
    }
   }
}
