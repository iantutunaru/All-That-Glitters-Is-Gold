using System.Collections;
using Managers;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace AllThatGlittersIsGold.Tests.PlayMode
{
    public class AssemblyWiringPlayModeTests
    {
        [UnityTest]
        public IEnumerator TestRunIsPlayMode()
        {
            yield return null;
            
            Assert.IsTrue(Application.isPlaying);
            Assert.AreEqual(GameState.Playing, GameState.Playing);
        }
    }
}
