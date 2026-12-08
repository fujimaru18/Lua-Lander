using UnityEngine;
using System;
using UnityEngine.InputSystem;

public class Lander : MonoBehaviour
{

    public static Lander Instance { get; private set; }
    private const float GRAVITY_NORMAL = 0.7f;
    private const float FORCE = 700f;
    private const float TORQUE = 100f;

    private Rigidbody2D landerRb;
    private float landerFuelMax = 10f;
    private float landerFuel;
    private State state;

    public event EventHandler OnUpForce;
    public event EventHandler OnLeftForce;
    public event EventHandler OnRightForce;
    public event EventHandler OnBeforeForce;
    public event EventHandler<CoinPickupEventArgs> OnCoinPickup;
    public event EventHandler OnFuelPickup;

    public class CoinPickupEventArgs : EventArgs
    {
        public int coinValue;
        public CoinPickupEventArgs(int coinValue)
        {
            this.coinValue = coinValue;
        }
    }

    public event EventHandler<OnStateChangedEventArgs> OnStateChanged;
    public class OnStateChangedEventArgs : EventArgs
    {
        public State state;
    }

    public event EventHandler<LandingEventArgs> OnLanded;
    public class LandingEventArgs : EventArgs
    {
        public LandingType landingType;
        public int landingScore;
        public float dotVector;
        public float landingSpeed;
        public float scoreMultiplier;

        public LandingEventArgs(LandingType landingType, int landingScore, float dotVector, float landingSpeed, float scoreMultiplier)
        {
            this.landingType = landingType;
            this.landingScore = landingScore;
            this.dotVector = dotVector;
            this.landingSpeed = landingSpeed;
            this.scoreMultiplier = scoreMultiplier;
        }
    }

    public enum LandingType
    {
        Success,
        WrongLandingArea,
        TooSteepAngle,
        TooFastLanding
    }

    public enum State
    {
        WaitingToStart,
        Normal,
        GameOver,
    }

    private void SetState(State state)
    {
        this.state = state;
        OnStateChanged?.Invoke(this, new OnStateChangedEventArgs { state = state });
    }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            return;
        }
        Instance = this;
        landerFuel = landerFuelMax;
        landerRb = GetComponent<Rigidbody2D>();
        landerRb.gravityScale = 0f;
        state = State.WaitingToStart;
    }
    private void FixedUpdate()
    {
        OnBeforeForce?.Invoke(this, EventArgs.Empty);
        Move();
    }

    private void Move()
    {
        bool upArrowKey = GameInput.Instance.IsUpActionPressed();
        bool leftArrowKey = GameInput.Instance.IsLeftActionPressed();
        bool rightArrowKey = GameInput.Instance.IsRightActionPressed();
        switch (state)
        {
            default:
            case State.WaitingToStart:
                if (upArrowKey || leftArrowKey || rightArrowKey || GameInput.Instance.GetMovementInputVector2() != Vector2.zero)
                {
                    landerRb.gravityScale = GRAVITY_NORMAL;
                    SetState(State.Normal);
                }
                break;
            case State.Normal:
                if (landerFuel <= 0f)
                {
                    return;
                }
                if (upArrowKey || leftArrowKey || rightArrowKey || GameInput.Instance.GetMovementInputVector2() != Vector2.zero)
                {
                    ConsumeFuel();
                }
                float gamepadDeadzone = 0.5f;
                if (upArrowKey || GameInput.Instance.GetMovementInputVector2().y > gamepadDeadzone)
                {
                    landerRb.AddForce(transform.up * FORCE * Time.deltaTime);
                    OnUpForce?.Invoke(this, EventArgs.Empty);
                }
                if (leftArrowKey || GameInput.Instance.GetMovementInputVector2().x < -gamepadDeadzone)
                {
                    landerRb.AddTorque(TORQUE * Time.deltaTime);
                    OnLeftForce?.Invoke(this, EventArgs.Empty);
                }
                if (rightArrowKey || GameInput.Instance.GetMovementInputVector2().x > gamepadDeadzone)
                {
                    landerRb.AddTorque(-TORQUE * Time.deltaTime);
                    OnRightForce?.Invoke(this, EventArgs.Empty);
                }
                break;
            case State.GameOver:
                break;
        }

    }
    private void OnCollisionEnter2D(Collision2D collision2D)
    {
        float softLandingVelocityMagnitude = 4f;
        float dotVector = Vector2.Dot(transform.up, Vector2.up);
        float minDotVector = .90f;
        if (!collision2D.gameObject.TryGetComponent<LandingPad>(out LandingPad landingPad))
        {
            OnLanded?.Invoke(this, new LandingEventArgs(
                landingType: LandingType.WrongLandingArea,
                landingScore: 0,
                dotVector: 0,
                landingSpeed: 0,
                scoreMultiplier: 0));
            Debug.Log("Wrong Landing Area");
            SetState(State.GameOver);
            return;
        }
        float relativeVelocityMagnitude = collision2D.relativeVelocity.magnitude;
        if (relativeVelocityMagnitude > softLandingVelocityMagnitude)
        {
            OnLanded?.Invoke(this, new LandingEventArgs(
                 landingType: LandingType.TooFastLanding,
                 landingScore: 0,
                 dotVector: 0,
                 landingSpeed: relativeVelocityMagnitude,
                 scoreMultiplier: 0));
            Debug.Log("Too Fast Landing");
            SetState(State.GameOver);
            return;
        }
        if (dotVector < minDotVector)
        {
            OnLanded?.Invoke(this, new LandingEventArgs(
                 landingType: LandingType.TooSteepAngle,
                 landingScore: 0,
                 dotVector: dotVector,
                 landingSpeed: relativeVelocityMagnitude,
                 scoreMultiplier: 0));
            Debug.Log("Too Steep Angle");
            SetState(State.GameOver);
            return;
        }
        Debug.Log("Landed Successfully");

        float maxScoreAmountLandingAngle = 50f;
        float scoreDotVectorMultiplier = 10f;
        float landingAngleScore = maxScoreAmountLandingAngle - Mathf.Abs(dotVector - 1f) * scoreDotVectorMultiplier * maxScoreAmountLandingAngle;

        float maxScoreAmountLandingSpeed = 50f;
        float landingSpeedScore = (softLandingVelocityMagnitude - relativeVelocityMagnitude) / softLandingVelocityMagnitude * maxScoreAmountLandingSpeed;

        int landingScore = Mathf.RoundToInt(landingAngleScore + landingSpeedScore) * landingPad.GetScoreMultipler();

        OnLanded?.Invoke(this, new LandingEventArgs(
            landingType: LandingType.Success,
            landingScore: landingScore,
            dotVector: dotVector,
            landingSpeed: relativeVelocityMagnitude,
            scoreMultiplier: landingPad.GetScoreMultipler()));
        SetState(State.GameOver);
    }

    private void OnTriggerEnter2D(Collider2D collision2D)
    {
        if (collision2D.gameObject.TryGetComponent<Fuel>(out Fuel fuel))
        {
            float addFuelAmount = fuel.fuelValue;
            landerFuel += addFuelAmount;
            if (landerFuel + addFuelAmount > landerFuelMax)
            {
                landerFuel = landerFuelMax;
            }
            OnFuelPickup?.Invoke(this, EventArgs.Empty);
            fuel.DestroyFuel();
        }
        if (collision2D.gameObject.TryGetComponent<Coin>(out Coin coin))
        {
            coin.DestroyCoin();
            OnCoinPickup?.Invoke(this, new CoinPickupEventArgs(coin.GetCoinValue()));
        }
    }

    private void ConsumeFuel()
    {
        float fuelConsume = 1f;
        landerFuel -= fuelConsume * Time.deltaTime;
    }

    public float GetSpeedX()
    {
        return landerRb.linearVelocityX;
    }

    public float GetSpeedY()
    {
        return landerRb.linearVelocityY;
    }

    public float GetFuel()
    {
        return landerFuel;
    }

    public float GetFuelNormalized()
    {
        return landerFuel / landerFuelMax;
    }

}