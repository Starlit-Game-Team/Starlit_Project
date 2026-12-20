using UnityEngine;

namespace Structures
{
    [System.Serializable]
    public class EnemyFase
    {
        public int bosshp=10;
        public int beatPerSpawn = 3;
        public GameObject[] enemies;
    }

    public class ColorCoroutineInfo
    {
        public int priority { get; private set; }//esto es para que no se pueda modificar si no al inicio
        public Material material { get; private set; }

        public ColorCoroutineInfo(Material material, int priority)
        {
            this.priority = priority;
            this.material = material;
        }
    }
}

