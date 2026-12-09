using Photon.Pun;
using UnityEngine;

public class ChaseCamerarig : MonoBehaviourPun
{
    [SerializeField] private GameObject rootObject; // ここ配下から Model を探す（PlayerRootなど）
    [SerializeField] private string modelTag = "Model";

    private Transform model;

    void LateUpdate()
    {
        // Remote copies receive their pose from PhotonTransformView.
        if (!photonView.IsMine || model == null) return;

        transform.SetPositionAndRotation(model.position, model.rotation);
    }

    /// <summary>
    /// 引数で渡した GameObject の子階層から、Modelタグが付いた GameObject(Transform) を探して返す
    /// </summary>
    public void FindModel(GameObject root)
    {
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
        {
            if (t != null && t.CompareTag(modelTag))
            {
                model = t;
            }
        }
    }
}