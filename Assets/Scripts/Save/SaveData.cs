using System;
using UnityEngine;

namespace ZENGGame.Save
{
    [Serializable]
    public sealed class SaveData
    {
        public Vector3 playerPosition;
        public float playerHealth;
        public string savedAtUtc;
    }
}
