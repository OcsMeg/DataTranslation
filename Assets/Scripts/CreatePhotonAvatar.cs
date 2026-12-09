using Photon.Pun;
using UnityEngine;

public class CreatePhotonAvatar : MonoBehaviourPunCallbacks
{
    [SerializeField] private GameObject[] Targets = new GameObject[3];

    private readonly string[] anchorTags = { "CameraRig", "LHandTargetAnchor", "RHandTargetAnchor" };
    private readonly Transform[] anchors = new Transform[3];
    private Transform[] rigTransforms;

    public void ExecuteCreatePhotonAvatar(GameObject cameraRig)
    {
        // Include controller anchors that XR may enable after room entry.
        rigTransforms = cameraRig.GetComponentsInChildren<Transform>(true);
    }

    private void Update()
    {
        if (rigTransforms == null || !photonView.IsMine) return;

        for (int i = 0; i < anchors.Length && i < Targets.Length; i++)
        {
            if (Targets[i] == null) continue;

            if (anchors[i] == null || !anchors[i].gameObject.activeInHierarchy)
            {
                anchors[i] = FindActiveAnchor(anchorTags[i]);
            }

            if (anchors[i] != null)
            {
                Targets[i].transform.SetPositionAndRotation(anchors[i].position, anchors[i].rotation);
            }
        }
    }

    private Transform FindActiveAnchor(string tagName)
    {
        foreach (Transform candidate in rigTransforms)
        {
            if (candidate != null && candidate.gameObject.activeInHierarchy && candidate.CompareTag(tagName))
                return candidate;
        }

        return null;
    }
}
