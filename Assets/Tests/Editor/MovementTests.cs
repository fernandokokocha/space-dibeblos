using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class MovementTests
{
    [Test]
    public void PlayerMovement_DiagonalInputHasSameSpeedAsCardinalInput()
    {
        Vector3 cardinal = PlayerMovement.CalculateMovement(Vector2.right, 9f, 1f);
        Vector3 diagonal = PlayerMovement.CalculateMovement(Vector2.one, 9f, 1f);

        Assert.That(cardinal.magnitude, Is.EqualTo(9f).Within(0.001f));
        Assert.That(diagonal.magnitude, Is.EqualTo(cardinal.magnitude).Within(0.001f));
    }

    [Test]
    public void MobMovement_SpeedIsMeasuredInUnitsPerSecond()
    {
        Vector2 start = Vector2.zero;
        Vector2 target = Vector2.right * 10f;

        Vector2 afterOneSecond = Mob.CalculateNextPosition(start, target, 4f, 1f);
        Vector2 afterPhysicsTick = Mob.CalculateNextPosition(start, target, 4f, 0.02f);

        Assert.That(afterOneSecond.x, Is.EqualTo(4f).Within(0.001f));
        Assert.That(afterPhysicsTick.x, Is.EqualTo(0.08f).Within(0.001f));
    }

    [Test]
    public void FreshDruid_IsFasterThanChargerApproachWithoutDiagonalMovement()
    {
        GameSetup setup = ScriptableObject.CreateInstance<GameSetup>();
        GameObject player = new GameObject("Fresh Druid");

        try
        {
            setup.klass = "Druid";
            setup.Setup();
            Stats stats = player.AddComponent<Stats>();
            stats.Setup(setup);

            GameObject elitePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Project/Prefabs/MobElite.prefab");
            Assert.That(elitePrefab, Is.Not.Null);
            float eliteSpeed = elitePrefab.GetComponent<Mob>().speed;

            Assert.That(stats.movementSpeed, Is.EqualTo(9f).Within(0.001f));
            Assert.That(eliteSpeed, Is.EqualTo(2.4f).Within(0.001f));
            Assert.That(stats.movementSpeed, Is.GreaterThan(eliteSpeed));
        }
        finally
        {
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(setup);
        }
    }
}
