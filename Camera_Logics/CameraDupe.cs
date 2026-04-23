using PurrNet;
using UnityEngine;

public class CameraDupe : NetworkBehaviour
{

    [SerializeField] private Transform dupeObject;

    protected override void OnSpawned()
    {
        base.OnSpawned();

        enabled = isOwner;

    }


    private void Update()
    {
        if(!dupeObject)
        {
            return;
        }
        transform.rotation = dupeObject.rotation;
    }

}
