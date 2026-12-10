using System;
using System.Collections;
using System.Linq;
using TMPro;
using tsyk5.MobileHapticFeedback;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.SocialPlatforms.Impl;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

public class DragShootScript : MonoBehaviour
{
    public InputActionAsset inputActions;

    //These Variables MUST be public as Private Serialization of the fields breaks code 
    public float power = 10f;
    public float maxDragDistance = 5f;
    public int trajectoryResolution = 30;
    public Color color;
    public int Score;
    public TMP_Text ScoreText;

    public GameObject dieScore;
    public TMP_Text DieScoreText;

    public Canvas MainCanvas;
    public GameObject Particle;
    public int stepmultiplier;

    public GameObject Platform1;
    public GameObject Platform2;

    public GameObject Scroll;


    private bool shootingDisabled = false;
    private bool grounded = true;
    private bool hasDied;
    private Rigidbody rb;
    private Camera cam;
    private Vector3 startPoint;
    private LineRenderer lineRenderer;
    private InputAction touchDrag;
    private Vector2 MainTouchVector;
    private Vector2 CurrentDragVector;
    private GameObject LastCollidedObject;
    private bool RoutineActive;
    private Color FloorNewColor;
    private Color FloorOldColor;

    public GameObject SaveGame;
    private GameSaveScript SavegamePointer;


    public GameObject collidedObject;
    const int RGBMax = 255;


    



    private void Awake()
    {

        EnhancedTouchSupport.Enable();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        /*        if (SavegamePointer == null)
                {
                    throw new InvalidDataSourceException("Error Getting SaveGame, No Save Game Found, Failed To Create New Save Game");
                }*/


        hasDied = false;
        EnhancedTouchSupport.Enable();
        Application.targetFrameRate = 60;
        touchDrag = inputActions.FindAction("TouchDrag");
        GetComponent<Rigidbody>().mass = 1;
        color = new Color(UnityEngine.Random.Range(0.5f, 1f), UnityEngine.Random.Range(0.5f, 1f), UnityEngine.Random.Range(0.5f, 1f));
        GetComponent<MeshRenderer>().material.color = color;
        GetComponent<LineRenderer>().material.color = color + new Color(0.1f,0.1f,0.1f, 0.5f);
        

        rb = GetComponent<Rigidbody>();
        cam = Camera.main;
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.enabled = false;

        Screen.orientation = ScreenOrientation.LandscapeLeft;

        Screen.autorotateToLandscapeLeft = true;
        Screen.autorotateToLandscapeRight = true;
        Screen.autorotateToPortrait = false;
        Screen.autorotateToPortraitUpsideDown = false;
        Screen.orientation = ScreenOrientation.AutoRotation;

        SavegamePointer = GameSaveScript.First;


    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            grounded = true;
            rb.linearVelocity = Vector3.zero;
            if (LastCollidedObject != collision.gameObject && LastCollidedObject != null)
            {
                
                //In-game Stuff
                Score++;
                LastCollidedObject = collision.gameObject;

                var main = Particle.gameObject.GetComponent<ParticleSystem>().main;
                main.startColor = FloorNewColor;
                main.maxParticles = Score * 2;
                Instantiate(Particle, this.transform.position - new Vector3(0f, 0.5f, 4f), new Quaternion(0, -180, 0, 0));

                FloorNewColor = new Color(UnityEngine.Random.Range(0.5f, 1f), UnityEngine.Random.Range(0.5f, 1f), UnityEngine.Random.Range(0.5f, 1f));
                FloorOldColor = collision.gameObject.GetComponent<MeshRenderer>().material.color;

                MobileHapticFeedback.PlayImpact(ImpactStyle.Medium);
                MobileHapticFeedback.PlaySelection();
 




                StartCoroutine(collision.gameObject.GetComponent<GroundScript>().ColorChange(FloorOldColor, FloorNewColor));





                //Save Data Stuff
                if (SavegamePointer.currentData.highscore <= Score)
                {
                    SavegamePointer.currentData.highscore = Score;
                    SavegamePointer.SaveGame(SavegamePointer.currentData);
                }

                //Output

                ScoreText.text = "Score: " + Score + " Hi: " + SavegamePointer.currentData.highscore;

                //Update Color

                Color Platform1Color = Platform1.GetComponent<MeshRenderer>().material.color;
                Color Platform2Color = Platform2.GetComponent<MeshRenderer>().material.color;

                Color PlayerNewColor = new Color(((Platform1Color.r + Platform2Color.r) / 2f), ((Platform1Color.g + Platform2Color.g) / 2f), ((Platform1Color.b + Platform2Color.b) / 2f), 1f);



                Color.RGBToHSV(PlayerNewColor, out float H, out float S, out float V);
                PlayerNewColor = Color.HSVToRGB(H + 0.5f % 1f, S, V);
                PlayerNewColor = new Color(Mathf.Clamp(PlayerNewColor.r,0.2f,1f),Mathf.Clamp(PlayerNewColor.g,0.2f,1f),Mathf.Clamp(PlayerNewColor.b,0.2f,1f));

                GetComponent<MeshRenderer>().material.color = PlayerNewColor;
                GetComponent<LineRenderer>().material.color = PlayerNewColor + new Color(0.1f, 0.1f, 0.1f, 0.5f);



            }
            else if (LastCollidedObject == null) 
            {
                LastCollidedObject = collision.gameObject;
                FloorOldColor = collision.gameObject.GetComponent<MeshRenderer>().materials.ElementAt(0).color;
                FloorNewColor = new Color(UnityEngine.Random.Range(0.5f, 1f), UnityEngine.Random.Range(0.5f, 1f), UnityEngine.Random.Range(0.5f, 1f));
                StartCoroutine(collision.gameObject.GetComponent<GroundScript>().ColorChange(FloorOldColor, FloorNewColor));
            }


        }
        else if (collision.gameObject.tag == "Destroyer")
        {
            StartCoroutine(die());
        }
    }


    IEnumerator die()
    {
        if (!hasDied)
        {
            hasDied = true;

            SavegamePointer.UpdateTopScores(Score);
            MobileHapticFeedback.PlayImpact(intensity: 1f, sharpness: 0.5f, durationSec: 1);
            MobileHapticFeedback.PlaySelection();
            ScoreText.text = "";
            dieScore.SetActive(true); ;
            DieScoreText.text = "Your Final Score: " + Score;
            yield return new WaitForSeconds(2);
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainScene");
        }

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "AntiShoot")
        {
            shootingDisabled = true;
            lineRenderer.enabled = false;
        }
    }

    private void OnCollisionExit(Collision _collision)
    {
        collidedObject = _collision.gameObject;

        // Should only continue if leaving ground
        if (_collision.gameObject.tag != "Ground" || _collision.gameObject == gameObject)
            return;

        _collision.gameObject.GetComponent<GroundScript>().StartShrinking();




    }

    void Update()
    {
        if (grounded == true && MainCanvas.GetComponent<PauseMenuScript>().isPaused == false && shootingDisabled == false)
        {
            // Check if drag released this frame
            Vector2 releaseDirection = GetReleasedDragDirection();
            if (releaseDirection != Vector2.zero && releaseDirection.y > 0)
            {
                lineRenderer.enabled = false;
                rb.AddForce(Vector2.ClampMagnitude(releaseDirection, maxDragDistance), ForceMode.Impulse);
                grounded = false;
            }
            if (releaseDirection != Vector2.zero && releaseDirection.y < 0)
            {
                lineRenderer.enabled = false;
                rb.AddForce(Vector2.ClampMagnitude(-releaseDirection, maxDragDistance), ForceMode.Impulse);
                grounded = false;
            }
            else
            {
                // If Not Released Do This
                Vector2 lineDirection = GetCurrentDragDirection();
                if (lineDirection != Vector2.zero)
                {
                    lineRenderer.enabled = true;
                    ShowTrajectory(lineDirection * power);
                    Scroll.SetActive(false);
                }
            }

        }



    }
    void ShowTrajectory(Vector2 initialForce)
    {
        lineRenderer.positionCount = trajectoryResolution;

        Vector3[] points = new Vector3[trajectoryResolution];

        //Because I am changing the mass of the rigid body this could break things:: \_(0_0)_/
        Vector3 velocity = initialForce / rb.mass * Time.fixedDeltaTime;

        Vector3 startPos = transform.position;

        float midpointTime = -velocity.y / Physics.gravity.y;
        float scalar = midpointTime / (stepmultiplier * points.Length);

        for (int i = 0; i < points.Length; i++)
        {
            float t = i * scalar;
            float step = t * stepmultiplier;
            Vector3 pos = (startPos + velocity * step + 0.5f * Physics.gravity * step * step);

            pos.z = -1;
            points[(int)i] = pos;

        }
        lineRenderer.SetPositions(points);
    }

    Vector2 GetCurrentDragDirection()
    {
        foreach (Touch CurrentTouch in Touch.activeTouches)
        {
            if (CurrentTouch.isInProgress)
            {
                return CurrentTouch.screenPosition - CurrentTouch.startScreenPosition;
            }
        }
        return Vector2.zero;
    }

    Vector2 GetReleasedDragDirection()
    {
        foreach (Touch CurrentTouch in Touch.activeTouches)
        {
            if (CurrentTouch.phase == TouchPhase.Ended)
            {
                return CurrentTouch.screenPosition - CurrentTouch.startScreenPosition;
            }
        }
        return Vector2.zero;
    }

    Color InvertColor( Color color)
    {

        return new Color(RGBMax - color.r, RGBMax - color.g, RGBMax - color.b, 100);
    }


}
