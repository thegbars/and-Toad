using UnityEngine;

public class FlowerManager : MonoBehaviour
{
    // Singleton instance
    public static FlowerManager instance;
    
    // Array for 7 flowers - true means collected
    public bool[] collectedFlowers = new bool[7];
    public int collectedFlowerCount = 0;
    
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // This is what prevents the obj from being destroyed so state isn't lost
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    // Mark a flower as collected
    public void CollectFlower(int flowerIndex)
    {
        if (flowerIndex >= 0 && flowerIndex < collectedFlowers.Length)
        {
            collectedFlowers[flowerIndex] = true;
        }
    }
    
    // Check if a flower has been collected
    public bool IsFlowerCollected(int flowerIndex)
    {
        if (flowerIndex >= 0 && flowerIndex < collectedFlowers.Length)
        {
            return collectedFlowers[flowerIndex];
        }
        return false;
    }
}