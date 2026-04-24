using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Melanchall.DryWetMidi.Core;
using Melanchall.DryWetMidi.Interaction;
using System.IO;
using UnityEngine.Networking;
using System;

public class SongManager : MonoBehaviour
{
    public static SongManager Instance;

    public AudioSource audioSource;
    public Lane[] lanes;

    public float songDelayInSeconds;
    public double marginOfError;

    public int inputDelayInMilliseconds;

    public string fileLocation;

    public float noteTime;
    public float noteSpawnY;
    public float noteTapY;

    public float noteDespawnY
    {
        get
        {
            return noteTapY - (noteSpawnY - noteTapY);
        }
    }

    public static MidiFile midiFile;

    bool songStarted = false;
    bool endShown = false;

    void Awake()
    {
        Instance = this;

        // ✅ Prevent audio from playing automatically on scene load
        audioSource.playOnAwake = false;
        audioSource.Stop();
    }

    void Start()
    {
        if (Application.streamingAssetsPath.StartsWith("http://") ||
            Application.streamingAssetsPath.StartsWith("https://"))
        {
            StartCoroutine(ReadFromWebsite());
        }
        else
        {
            ReadFromFile();
        }
    }

    IEnumerator ReadFromWebsite()
    {
        using (UnityWebRequest www =
            UnityWebRequest.Get(
                Application.streamingAssetsPath + "/" + fileLocation))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(www.error);
            }
            else
            {
                byte[] results = www.downloadHandler.data;

                using (var stream = new MemoryStream(results))
                {
                    midiFile = MidiFile.Read(stream);
                    GetDataFromMidi();
                }
            }
        }
    }

    void ReadFromFile()
    {
        midiFile =
            MidiFile.Read(
                Application.streamingAssetsPath + "/" + fileLocation);

        GetDataFromMidi();
    }

    public void GetDataFromMidi()
    {
        var notes = midiFile.GetNotes();

        var array =
            new Melanchall.DryWetMidi.Interaction.Note[notes.Count];

        notes.CopyTo(array, 0);

        foreach (var lane in lanes)
        {
            lane.SetTimeStamps(array);
        }
    }

    // ✅ Called by the Start button via UIManager
    public void BeginSong()
    {
        if (!songStarted)
        {
            songStarted = true;
            Invoke(nameof(StartSong), songDelayInSeconds);
        }
    }

    void StartSong()
    {
        audioSource.Play();
    }

    public bool IsSongStarted()
    {
        return songStarted;
    }

    public static double GetAudioSourceTime()
    {
        return
            (double)Instance.audioSource.timeSamples /
            Instance.audioSource.clip.frequency;
    }

    void Update()
    {
        // ✅ Only check for song end after it has actually started
        if (!songStarted)
            return;

        if (!audioSource.isPlaying &&
            audioSource.time > 0 &&
            !endShown)
        {
            endShown = true;
            FindObjectOfType<UIManager>().ShowEndMenu();
        }
    }
}