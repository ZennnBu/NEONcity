using UnityEngine;

namespace NeonCity
{
    public class VehicleInteraction : MonoBehaviour
    {
        [SerializeField] PlayerMotor player;
        [SerializeField] ThirdPersonCamera cameraRig;
        [SerializeField] ArcadeCarController nearbyVehicle;
        static ArcadeCarController activeVehicle;
        public static bool IsPlayerDriving => activeVehicle != null;
        public static bool IsDriving(ArcadeCarController car) => activeVehicle == car;

        void Update()
        {
            if (MobileControls.ConsumeInteract() || Input.GetKeyDown(KeyCode.F))
            {
                if (activeVehicle != null) ExitVehicle();
                else if (nearbyVehicle != null) EnterVehicle();
            }
        }

        void OnTriggerEnter(Collider other)
        {
            var car = other.GetComponentInParent<ArcadeCarController>();
            if (car != null) nearbyVehicle = car;
        }

        void OnTriggerExit(Collider other)
        {
            var car = other.GetComponentInParent<ArcadeCarController>();
            if (car != null && nearbyVehicle == car) nearbyVehicle = null;
        }

        void EnterVehicle()
        {
            if (player == null || nearbyVehicle == null) return;
            activeVehicle = nearbyVehicle;
            player.gameObject.SetActive(false);
            if (cameraRig != null) cameraRig.Target = activeVehicle.transform;
        }

        void ExitVehicle()
        {
            if (player == null || activeVehicle == null) return;
            Transform car = activeVehicle.transform;
            player.transform.position = car.position + car.right * 2.2f + Vector3.up * 0.2f;
            player.gameObject.SetActive(true);
            if (cameraRig != null) cameraRig.Target = player.transform;
            activeVehicle = null;
        }

        public void SetPlayer(PlayerMotor value) => player = value;
        public void SetCamera(ThirdPersonCamera value) => cameraRig = value;
        public void SetNearbyVehicle(ArcadeCarController value) => nearbyVehicle = value;
    }
}