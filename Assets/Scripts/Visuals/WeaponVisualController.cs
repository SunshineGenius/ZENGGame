using UnityEngine;
using ZENGGame.Equipment;
using ZENGGame.Inventory;

namespace ZENGGame.Visuals
{
    /// <summary>
    /// Pure visual bridge: Inventory/Equipment decide what is equipped;
    /// this component only creates and destroys hand-held visual models.
    /// Never assign pickup prefabs containing PickupItem here.
    /// </summary>
    public sealed class WeaponVisualController : MonoBehaviour
    {
        [Header("Existing equipment component on Player")]
        [SerializeField] private EquipmentComponent equipment;

        [Header("Humanoid animator on PlayerVisual model")]
        [SerializeField] private Animator humanoidAnimator;

        [Header("Optional manual sockets (for non-Humanoid models)")]
        [SerializeField] private Transform rightHandSocket;
        [SerializeField] private Transform leftHandSocket;

        [Header("Visual-only prefabs (NO PickupItem, NO hit collider)")]
        [SerializeField] private GameObject longswordVisualPrefab;
        [SerializeField] private GameObject shieldVisualPrefab;

        [Header("Right hand local offset")]
        [SerializeField] private Vector3 swordLocalPosition;
        [SerializeField] private Vector3 swordLocalRotation;
        [SerializeField] private Vector3 swordLocalScale = Vector3.one;

        [Header("Left hand local offset")]
        [SerializeField] private Vector3 shieldLocalPosition;
        [SerializeField] private Vector3 shieldLocalRotation;
        [SerializeField] private Vector3 shieldLocalScale = Vector3.one;

        [Header("Diagnostics")]
        [SerializeField] private bool logChanges = true;

        private GameObject swordInstance;
        private GameObject shieldInstance;
        private ItemDefinition shownRight;
        private ItemDefinition shownLeft;

        private void Awake()
        {
            if (equipment == null) equipment = GetComponent<EquipmentComponent>();
            ResolveSockets();
        }

        private void OnEnable()
        {
            if (equipment == null) equipment = GetComponent<EquipmentComponent>();
            if (equipment != null) equipment.EquipmentChanged += RefreshVisuals;
        }

        private void Start()
        {
            ResolveSockets();
            RefreshVisuals();
        }

        private void OnDisable()
        {
            if (equipment != null) equipment.EquipmentChanged -= RefreshVisuals;
        }

        [ContextMenu("Refresh Equipment Visuals")]
        public void RefreshVisuals()
        {
            if (equipment == null) return;
            ResolveSockets();

            ItemDefinition desiredRight = equipment.RightHand;
            ItemDefinition desiredLeft = equipment.LeftHand;

            // Recreate only when equipment changed, or an instance is unexpectedly missing.
            bool wantSword = desiredRight != null && desiredRight.equipmentKind == EquipmentKind.Longsword;
            if (desiredRight != shownRight || (wantSword && swordInstance == null) || (!wantSword && swordInstance != null))
            {
                RemoveInstance(ref swordInstance);
                if (wantSword)
                    swordInstance = CreateVisual(longswordVisualPrefab, rightHandSocket,
                        swordLocalPosition, swordLocalRotation, swordLocalScale, "Longsword");
                shownRight = desiredRight;
            }

            bool wantShield = desiredLeft != null && desiredLeft.equipmentKind == EquipmentKind.Shield;
            if (desiredLeft != shownLeft || (wantShield && shieldInstance == null) || (!wantShield && shieldInstance != null))
            {
                RemoveInstance(ref shieldInstance);
                if (wantShield)
                    shieldInstance = CreateVisual(shieldVisualPrefab, leftHandSocket,
                        shieldLocalPosition, shieldLocalRotation, shieldLocalScale, "Shield");
                shownLeft = desiredLeft;
            }

            if (logChanges)
                Debug.Log($"WeaponVisuals: right={(desiredRight ? desiredRight.displayName : "Empty")}, " +
                          $"left={(desiredLeft ? desiredLeft.displayName : "Empty")}, " +
                          $"twoHanded={equipment.IsTwoHanded}", this);
        }

        private void ResolveSockets()
        {
            if (humanoidAnimator == null) return;
            if (!humanoidAnimator.isHuman)
            {
                // Manually assigned socket transforms still work for Generic rigs.
                return;
            }

            if (rightHandSocket == null)
                rightHandSocket = humanoidAnimator.GetBoneTransform(HumanBodyBones.RightHand);
            if (leftHandSocket == null)
                leftHandSocket = humanoidAnimator.GetBoneTransform(HumanBodyBones.LeftHand);
        }

        private GameObject CreateVisual(GameObject prefab, Transform socket,
            Vector3 localPosition, Vector3 localRotation, Vector3 localScale, string label)
        {
            if (prefab == null || socket == null)
            {
                Debug.LogWarning($"WeaponVisuals: missing {label} prefab or hand socket.", this);
                return null;
            }

            GameObject instance = Instantiate(prefab, socket, false);
            instance.name = label + "_EquippedVisual";
            instance.transform.localPosition = localPosition;
            instance.transform.localRotation = Quaternion.Euler(localRotation);
            instance.transform.localScale = localScale;
            return instance;
        }

        private void RemoveInstance(ref GameObject instance)
        {
            if (instance == null) return;
            if (Application.isPlaying) Destroy(instance);
            else DestroyImmediate(instance);
            instance = null;
        }
    }
}
