using UnityEngine;

namespace MediatorPattern
{
    public class HeroMediator
    {
        HeroStats stats;
        HeroHealth health;

        public HeroMediator(HeroStats stats, HeroHealth health)
        {
            this.stats = stats;
            this.health = health;
        }

        public void ChangeStats(int changeAmount)
        {
            stats.AdjustStats(changeAmount);
        }

        public void Heal(int healAmount)
        {
            health.Heal(healAmount);
        }

        public void Damage(int damageAmount)
        {
            health.TakeDamage(damageAmount);
        }
    }
    
    public class Hero : MonoBehaviour
    {
        // old (BAD) :
        // public HeroStats Stats { get; private set; }
        // public HeroHealth Health { get; private set; }
        
        // New :
        HeroStats stats;
        HeroHealth health;
        HeroMediator mediator;

        private void Awake()
        {
            stats = new HeroStats();
            health = new HeroHealth();
            ServiceLocator.Global.Register(mediator = new HeroMediator(stats, health));
        }
    }

    public class HeroStats
    {
        int currentStats;

        public void AdjustStats(int changeAmount)
        {
            currentStats += changeAmount;
        }
    }
    public class HeroHealth
    {
        int health;

        public void Heal(int healthAmount)
        {
            health += healthAmount;
        }
        public void TakeDamage(int damageAmount)
        {
            health -= damageAmount;
        }
    }
}