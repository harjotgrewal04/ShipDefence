using UnityEngine;

public class ShopMenu : MonoBehaviour
{
    public GameBehaviour game;
    public BaseStats baseStats;
    [SerializeField] private PlayerShooting playerShooting;

    
    
    public void UpgradeBaseHealth()
    {
        if (game.money >= 200)
        {
            baseStats.UpgradeHealth();
            game.money -= 200;
        }
    }

    public void RestoreBaseHP()
    {
        if (game.money >= 1500)
        {
            baseStats.RestoreHealth();
            game.money -= 1500;
        }
    }
    public void UpgradeCannon()
    {
        if (game.money< 500){
            return;
        }

        playerShooting.UpgradeCannonDamage();
        game.money -= 500;
    }
}
