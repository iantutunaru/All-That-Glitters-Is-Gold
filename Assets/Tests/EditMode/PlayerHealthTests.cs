using System.Reflection;
using NUnit.Framework;
using Player;
using UnityEngine;

namespace AllThatGlittersIsGold.Tests.EditMode
{
    public class PlayerHealthTests
    {
        private GameObject _gameObject;
        private PlayerHealth _health;

        [SetUp]
        public void SetUp()
        {
            _gameObject = new GameObject("PlayerHealth Test");
            _health = _gameObject.AddComponent<PlayerHealth>();

            MethodInfo awakeMethod = typeof(PlayerHealth).GetMethod(
                "Awake",
                BindingFlags.Instance | BindingFlags.NonPublic);

            Assert.That(awakeMethod, Is.Not.Null, "PlayerHealth.Awake could not be found.");
            awakeMethod.Invoke(_health, null);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_gameObject);
        }

        [Test]
        public void StartsAtMaximumHealth()
        {
            Assert.That(_health.MaxHealth, Is.GreaterThan(0));
            Assert.That(_health.CurrentHealth, Is.EqualTo(_health.MaxHealth));
        }

        [Test]
        public void TakeDamage_ReducesHealthAndRaisesEvents()
        {
            int reportedDamage = 0;
            int reportedHealth = -1;

            _health.Damaged += damage => reportedDamage = damage;
            _health.HealthChanged += health => reportedHealth = health;

            _health.TakeDamage(1);

            Assert.That(_health.CurrentHealth, Is.EqualTo(_health.MaxHealth - 1));
            Assert.That(reportedDamage, Is.EqualTo(1));
            Assert.That(reportedHealth, Is.EqualTo(_health.MaxHealth - 1));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void TakeDamage_WithNonPositiveAmount_IsIgnored(int damage)
        {
            _health.TakeDamage(damage);

            Assert.That(_health.CurrentHealth, Is.EqualTo(_health.MaxHealth));
        }

        [Test]
        public void TakeDamage_DuringInvincibility_IsIgnored()
        {
            _health.TakeDamage(1);
            int healthAfterFirstHit = _health.CurrentHealth;

            _health.TakeDamage(1);

            Assert.That(_health.CurrentHealth, Is.EqualTo(healthAfterFirstHit));
        }

        [Test]
        public void LethalDamage_ClampsAtZeroAndRaisesDied()
        {
            int deathEventCount = 0;
            _health.Died += () => deathEventCount++;

            _health.TakeDamage(_health.MaxHealth + 10);

            Assert.That(_health.CurrentHealth, Is.EqualTo(0));
            Assert.That(deathEventCount, Is.EqualTo(1));
        }

        [Test]
        public void Heal_RestoresHealthAndRaisesEvents()
        {
            _health.TakeDamage(1);

            int reportedHealing = 0;
            int reportedHealth = -1;

            _health.Healed += healing => reportedHealing = healing;
            _health.HealthChanged += health => reportedHealth = health;

            _health.Heal(1);

            Assert.That(_health.CurrentHealth, Is.EqualTo(_health.MaxHealth));
            Assert.That(reportedHealing, Is.EqualTo(1));
            Assert.That(reportedHealth, Is.EqualTo(_health.MaxHealth));
        }

        [Test]
        public void Heal_ClampsAtMaximumHealth()
        {
            _health.TakeDamage(1);

            int reportedHealing = 0;
            _health.Healed += healing => reportedHealing = healing;

            _health.Heal(100);

            Assert.That(_health.CurrentHealth, Is.EqualTo(_health.MaxHealth));
            Assert.That(reportedHealing, Is.EqualTo(1));
        }

        [Test]
        public void Heal_AtMaximumHealth_IsIgnored()
        {
            int healEventCount = 0;
            _health.Healed += _ => healEventCount++;

            _health.Heal(1);

            Assert.That(_health.CurrentHealth, Is.EqualTo(_health.MaxHealth));
            Assert.That(healEventCount, Is.EqualTo(0));
        }

        [Test]
        public void Heal_AfterDeath_IsIgnored()
        {
            _health.TakeDamage(_health.MaxHealth);

            int healEventCount = 0;
            _health.Healed += _ => healEventCount++;

            _health.Heal(1);

            Assert.That(_health.CurrentHealth, Is.EqualTo(0));
            Assert.That(healEventCount, Is.EqualTo(0));
        }
    }
}