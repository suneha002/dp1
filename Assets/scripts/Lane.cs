using Melanchall.DryWetMidi.Interaction;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Lane : MonoBehaviour
{
    public Melanchall.DryWetMidi.MusicTheory.NoteName noteRestriction;

    public Key input;
    public GameObject notePrefab;
     public Transform arrowTransform; // ← drag your arrow GameObject here in Inspector

    List<Note> notes = new List<Note>();
    public List<double> timeStamps = new List<double>();

    int spawnIndex = 0;
    int inputIndex = 0;

    public void SetTimeStamps(Melanchall.DryWetMidi.Interaction.Note[] array)
    {
        foreach (var note in array)
        {
            if (note.NoteName == noteRestriction)
            {
                var metricTimeSpan =
                    TimeConverter.ConvertTo<MetricTimeSpan>(
                        note.Time,
                        SongManager.midiFile.GetTempoMap()
                    );

                timeStamps.Add(
                    (double)metricTimeSpan.Minutes * 60f +
                    metricTimeSpan.Seconds +
                    (double)metricTimeSpan.Milliseconds / 1000f
                );
            }
        }
    }

    void Update()
    {
        // ✅ Do nothing until Start button is pressed
        if (!SongManager.Instance.IsSongStarted())
            return;

        SpawnNotes();
        CheckInput();
    }

    void SpawnNotes()
    {
        if (spawnIndex >= timeStamps.Count)
            return;

        if (SongManager.GetAudioSourceTime() >=
            timeStamps[spawnIndex] - SongManager.Instance.noteTime)
        {
            var noteObject = Instantiate(notePrefab, transform);
            Note noteComponent = noteObject.GetComponent<Note>();

            noteComponent.assignedTime = (float)timeStamps[spawnIndex];
            notes.Add(noteComponent);

            spawnIndex++;
        }
    }

    void CheckInput()
    {
        if (inputIndex >= timeStamps.Count)
            return;

        double timeStamp = timeStamps[inputIndex];
        double marginOfError = SongManager.Instance.marginOfError;
        double audioTime =
            SongManager.GetAudioSourceTime()
            - (SongManager.Instance.inputDelayInMilliseconds / 1000.0);

        // ✅ Player hit the key
        if (Keyboard.current[input].wasPressedThisFrame)
        {
            if (Math.Abs(audioTime - timeStamp) < marginOfError)
            {
                Hit();

                // ✅ Null check before destroying in case note already despawned
                if (inputIndex < notes.Count && notes[inputIndex] != null)
                    Destroy(notes[inputIndex].gameObject);

                inputIndex++;
            }
        }

        // ✅ Player missed — window has passed
        if (inputIndex < timeStamps.Count &&
            timeStamp + marginOfError <= audioTime)
        {
            Miss();
            inputIndex++;
        }
    }

   

private void Hit()
{
    ScoreManager.Hit();
    HitSparkle.Instance.Spawn(arrowTransform.position); // ← ADD THIS

    if (input == Key.LeftArrow)
        RCharacterController.Instance.ShowLeft();
    else if (input == Key.RightArrow)
        RCharacterController.Instance.ShowRight();
    else if (input == Key.UpArrow)
        RCharacterController.Instance.ShowUp();
    else if (input == Key.DownArrow)
        RCharacterController.Instance.ShowDown();
}

    private void Miss()
    {
        ScoreManager.Miss();

        RCharacterController.Instance.ShowMiss();
    }
}