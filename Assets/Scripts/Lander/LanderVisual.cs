using UnityEngine;
using System;
public class LanderVisual : MonoBehaviour
{
    [SerializeField] private ParticleSystem leftThrusterParticleSystem;
    [SerializeField] private ParticleSystem middleThrusterParticleSystem;
    [SerializeField] private ParticleSystem rightThrusterParticleSystem;
    [SerializeField] private GameObject landerExplosionVfx;

    private Lander lander;

    private void Awake()
    {
        lander = GetComponent<Lander>();
        lander.OnUpForce += Lander_onUpForce;
        lander.OnLeftForce += Lander_onLeftForce;
        lander.OnRightForce += Lander_onRightForce;
        lander.OnBeforeForce += Lander_beforeForce;

        leftThrusterParticleSystem.Stop();
        middleThrusterParticleSystem.Stop();
        rightThrusterParticleSystem.Stop();
    }

    private void Start()
    {
        lander.OnLanded += Lander_onLanded;
    }

    private void Lander_onLanded(object sender, Lander.LandingEventArgs e)
    {
        switch(e.landingType)
        {
            case Lander.LandingType.WrongLandingArea:
            case Lander.LandingType.TooSteepAngle:
            case Lander.LandingType.TooFastLanding:
                // Play explosion VFX
                Instantiate(landerExplosionVfx, transform.position, Quaternion.identity);
                gameObject.SetActive(false);
                break;
        }
    }

    private void Lander_beforeForce(object sender, EventArgs e)
    {
        leftThrusterParticleSystem.Stop();
        middleThrusterParticleSystem.Stop();
        rightThrusterParticleSystem.Stop();
    }

    private void Lander_onUpForce(object sender, EventArgs e)
    {
        middleThrusterParticleSystem.Play();
        leftThrusterParticleSystem.Play();
        rightThrusterParticleSystem.Play();
    }

    private void Lander_onLeftForce(object sender, EventArgs e)
    {
        rightThrusterParticleSystem.Play();
    }

    private void Lander_onRightForce(object sender, EventArgs e)
    {
        leftThrusterParticleSystem.Play();
    }
}
