using UnityEngine;

public class Health
{

    private int health { get; set; }

    private int maxHealth { get; set; }

    private int damageModifier { get; set; }

    private int healModifier { get; set; }

    public Health(int _startinghealth = 100, int _maxHealth = 100) {


        maxHealth = _maxHealth;
        health = _startinghealth;

        if (health > maxHealth)
        {
            health = maxHealth;
        }
    }

    public void dealDamagae(int damage) {

        health = health - damage * damageModifier;
    }

    public void heal(int heal)
    {

        health = health + heal * healModifier;
    }


    private void maxHealthCheck()
    {
        if (health > maxHealth)
        {
            health = maxHealth;
        }
    }

}
