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

    protected override void PostPipelineStageCallback(
        CinemachineVirtualCameraBase vcam,
        CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
    {
        if (enabled && stage == CinemachineCore.Stage.Finalize)
        {
            // Haetaan Cinemachinen laskema nykyinen sijainti (säilyttää esim. Y-akselin liikkeen)
            Vector3 pos = state.GetCorrectedPosition();

            // 1. Pakotetaan X-akseli pysymään TÄYSIN kiinteässä arvossa (ei seuraa kohdetta)
            pos.x = m_AbsoluteXPosition;

            // 2. Jos kameralle on asetettu kohde, lasketaan Z sen mukaan + sinun oma offsetisi
            if (vcam.Follow != null)
            {
                pos.z = vcam.Follow.position.z + m_ZOffset;
            }
            else
            {
                // Jos kohdetta ei ole, Z-akseli tottelee suoraan offsetia maailmassa
                pos.z = m_ZOffset;
            }

            // Syötetään lopullinen sijainti kameralle ja nollataan Cinemachinen omat korjaukset
            state.RawPosition = pos;
            state.PositionCorrection = Vector3.zero;
        }
    }
}