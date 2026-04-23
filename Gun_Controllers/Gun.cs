using PurrNet;
using System.Collections;
using System.Xml;
using UnityEngine;
using UnityEngine.Rendering;


public class Gun : NetworkBehaviour
{
    [Header("Weapon Statistics")]
    [SerializeField] private float range = 10f;
    [SerializeField] private int damage = 20;
    [SerializeField] private float fireRate = 0.5f;
    [SerializeField] private bool automatic;

    [Header("Weapon Recoil")]
    [SerializeField] private float recoilStrength = 1f;
    [SerializeField] private float recoilDuration = 0.1f;
    [SerializeField] private AnimationCurve recoilCurve;
    [SerializeField] private AnimationCurve rotationCurve;
    [SerializeField] private float rotationAmount = 25f;

    [Header("Raycasting Referencing Targets")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private LayerMask hitLayer;
    [SerializeField] private ParticleSystem muzzleFlash;

    [Header("Inverse Kinematics")]
    [SerializeField] private Transform handTarget_Left, handTarget_Right;
    [SerializeField] private Transform ikTarget_Left, ikTarget_Right;

    [Header("Vectors")]
    private float lastFired;
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private Coroutine recoilCoroutine;


    private void Start()
    {
        originalPosition = transform.localPosition;
        originalRotation = transform.localRotation;
    }

    private void Update()
    {

        SetIKTargets();

        if (!isOwner)
        {
            return;
        }

        if(automatic && !Input.GetKey(KeyCode.Mouse0) || !automatic && !Input.GetKeyDown(KeyCode.Mouse0))
        {
            return;
        }

        if(lastFired + fireRate > Time.unscaledTime)
        {
            return;
        }

        if(recoilCoroutine != null)
        {
            StopCoroutine(recoilCoroutine);
        }

        recoilCoroutine = StartCoroutine(PlayRecoil()); 
        PlayShotEffect();
        lastFired = Time.unscaledTime;

        if(!Physics.Raycast(cameraTransform.position, cameraTransform.forward, out var hit, range, hitLayer))
        {
            return;
        }

        if (!hit.transform.TryGetComponent(out PlayerHealth playerHealth))
            return;

        playerHealth.changeHealth(-damage);
        // Debug.Log($"Hit {hit.transform.name}"); To show who is hitting who

    }

    private void SetIKTargets()
    {
        ikTarget_Right.SetPositionAndRotation(handTarget_Right.position, handTarget_Right.rotation);
        ikTarget_Left.SetPositionAndRotation(handTarget_Left.position, handTarget_Right.rotation);
    }

    [ObserversRpc(runLocally:true)]
    private void PlayShotEffect()
    {
        if (muzzleFlash)
        {
            muzzleFlash.Play();
        }
        
    }

    private IEnumerator PlayRecoil()
    {
        float elapsedTime = 0f;

        while(elapsedTime < recoilDuration)
        {
            elapsedTime += Time.deltaTime;
            float curveTime = elapsedTime / recoilDuration;


            float recoilValue = recoilCurve.Evaluate(curveTime);
            Vector3 recoilOffset = Vector3.back * (recoilValue * recoilStrength);
            transform.localPosition = originalPosition + recoilOffset;

            float rotationValue = rotationCurve.Evaluate(curveTime);
            Vector3 rotationOffset = new Vector3(rotationValue * rotationAmount, 0f, 0f);
            transform.localRotation = originalRotation * Quaternion.Euler(rotationOffset);

            yield return null;
        }
        transform.localPosition = originalPosition;
        transform.localRotation = originalRotation;
    }
}
