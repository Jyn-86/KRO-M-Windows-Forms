using System;
using System.Collections.Generic;
using System.Text;
using NAudio.Wave;

namespace Krom_Windows_Course_VRS
{
    public class AudioPlayerService : IDisposable
    {
        private WaveOutEvent? _output;
        private AudioFileReader? _reader;

        public event EventHandler? TrackEnded;

        public float Volume
        {
            get => _reader?.Volume ?? 1f;
            set { if (_reader != null) _reader.Volume = Math.Clamp(value, 0f, 1f); }
        }

        public void Play(string filePath)
        {
            Stop();

            _reader = new AudioFileReader(filePath);
            _output = new WaveOutEvent();
            _output.Init(_reader);
            _output.PlaybackStopped += OnPlaybackStopped;
            _output.Play();
        }

        public void PauseOrResume()
        {
            if (_output == null) return;
            if (_output.PlaybackState == PlaybackState.Playing) _output.Pause();
            else if (_output.PlaybackState == PlaybackState.Paused) _output.Play();
        }

        public void Stop()
        {
            if (_output != null)
            {
                _output.PlaybackStopped -= OnPlaybackStopped;
                _output.Stop();
                _output.Dispose();
                _output = null;
            }

            _reader?.Dispose();
            _reader = null;
        }

        private void OnPlaybackStopped(object? sender, StoppedEventArgs e)
        {
            // Déclenché quand la piste arrive au bout (ou est coupée)
            TrackEnded?.Invoke(this, EventArgs.Empty);
        }

        public void Dispose() => Stop();
    }
}