using Managers;
using NUnit.Framework;
using UnityEngine;

namespace AllThatGlittersIsGold.Tests.EditMode
{
    public class GameFlowManagerTests
    {
        private GameObject _gameObject;
        private GameFlowManager _gameFlow;

        [SetUp]
        public void SetUp()
        {
            Time.timeScale = 1f;

            _gameObject = new GameObject("GameFlowManager Test");
            _gameFlow = _gameObject.AddComponent<GameFlowManager>();
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            Object.DestroyImmediate(_gameObject);
        }

        [Test]
        public void StartsInPlayingState()
        {
            Assert.That(_gameFlow.State, Is.EqualTo(GameState.Playing));
            Assert.That(Time.timeScale, Is.EqualTo(1f));
        }

        [Test]
        public void Pause_FromPlaying_ChangesStateAndTimeScale()
        {
            GameState observedState = default;
            int eventCount = 0;

            _gameFlow.StateChanged += state =>
            {
                observedState = state;
                eventCount++;
            };

            bool succeeded = _gameFlow.Pause();

            Assert.That(succeeded, Is.True);
            Assert.That(_gameFlow.State, Is.EqualTo(GameState.Paused));
            Assert.That(Time.timeScale, Is.EqualTo(0f));
            Assert.That(observedState, Is.EqualTo(GameState.Paused));
            Assert.That(eventCount, Is.EqualTo(1));
        }

        [Test]
        public void Resume_FromPaused_ReturnsToPlaying()
        {
            _gameFlow.Pause();

            bool succeeded = _gameFlow.Resume();

            Assert.That(succeeded, Is.True);
            Assert.That(_gameFlow.State, Is.EqualTo(GameState.Playing));
            Assert.That(Time.timeScale, Is.EqualTo(1f));
        }

        [Test]
        public void Resume_FromPlaying_IsRejected()
        {
            bool succeeded = _gameFlow.Resume();

            Assert.That(succeeded, Is.False);
            Assert.That(_gameFlow.State, Is.EqualTo(GameState.Playing));
        }

        [Test]
        public void EnterDying_FromPlaying_PausesGameplay()
        {
            bool succeeded = _gameFlow.EnterDying();

            Assert.That(succeeded, Is.True);
            Assert.That(_gameFlow.State, Is.EqualTo(GameState.Dying));
            Assert.That(Time.timeScale, Is.EqualTo(0f));
        }

        [Test]
        public void EnterDying_FromPaused_IsRejected()
        {
            _gameFlow.Pause();

            bool succeeded = _gameFlow.EnterDying();

            Assert.That(succeeded, Is.False);
            Assert.That(_gameFlow.State, Is.EqualTo(GameState.Paused));
        }

        [Test]
        public void EnterGameOver_ChangesStateAndRaisesEvent()
        {
            GameState observedState = default;
            _gameFlow.StateChanged += state => observedState = state;

            _gameFlow.EnterGameOver();

            Assert.That(_gameFlow.State, Is.EqualTo(GameState.GameOver));
            Assert.That(observedState, Is.EqualTo(GameState.GameOver));
            Assert.That(Time.timeScale, Is.EqualTo(0f));
        }
    }
}