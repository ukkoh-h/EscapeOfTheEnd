using UnityEngine;
using Unity.Cinemachine;

[ExecuteInEditMode]
[SaveDuringPlay]
[AddComponentMenu("Cinemachine/Extensions/Cinemachine Permanent Lock X")]
public class CinemachinePermanentLockX : CinemachineExtension
{
    [Header("X Axis Absolute Lock")]
    [Tooltip("Kameran X-sijainti lukittuu TÄYSIN tähän maailmankoordinaattiin.")]
    public float m_AbsoluteXPosition = 0f;

    [Header("Z Axis Manual Offset")]
    [Tooltip("Voit muuttaa tätä Z-arvoa itse lennosta vapaasti.")]
    public float m_ZOffset = -5f;

    [Header("Rotation Lock")]
    [Tooltip("Kiinteä maailmankoordinaatin Y-akselin pyörintä (Yaw / sivusuunta).")]
    public float m_TargetRotationY = 0f;
    [Tooltip("Kiinteä maailmankoordinaatin Z-akselin pyörintä (Roll / kallistus).")]
    public float m_TargetRotationZ = 0f;

    protected override void PostPipelineStageCallback(
        CinemachineVirtualCameraBase vcam,
        CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
    {
        if (enabled && stage == CinemachineCore.Stage.Finalize)
        {
            // --- SIJAINTI (POSITION) ---
            Vector3 pos = state.GetCorrectedPosition();
            pos.x = m_AbsoluteXPosition;

            if (vcam.Follow != null)
            {
                pos.z = vcam.Follow.position.z + m_ZOffset;
            }
            else
            {
                pos.z = m_ZOffset;
            }

            state.RawPosition = pos;
            state.PositionCorrection = Vector3.zero;

            // --- ROTAATIO (ROTATION) ---
            // Haetaan nykyinen orientaatio ja erotetaan siitä X-akselin pyörintä (pitch)
            Quaternion currentRotation = state.GetCorrectedOrientation();
            float currentEulerX = currentRotation.eulerAngles.x;

            // Luodaan uusi rotaatio, jossa Y ja Z on lukittu, mutta nykyinen X säilytetään
            Quaternion lockedRotation = Quaternion.Euler(currentEulerX, m_TargetRotationY, m_TargetRotationZ);

            // Syötetään uusi rotaatio kameralle ja nollataan korjaukset
            state.RawOrientation = lockedRotation;
            state.OrientationCorrection = Quaternion.identity;
        }
    }
}
