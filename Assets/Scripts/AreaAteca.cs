using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;


public class AreaAteca : MonoBehaviour
{
    
    public InputActionAsset inputActions;

    private InputAction m_tapOn;
    private InputAction m_tapOff;
    private InputAction m_position;
    private InputAction m_touch;
    private InputAction m_drag;


    private GameObject objetGrabbed;


    public GameObject Ui;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {

        inputActions.FindActionMap("Player").Enable();

        m_position = inputActions.FindAction("TouchPosition");
        m_touch = inputActions.FindAction("Touch");

        m_tapOn = inputActions.FindAction("TapOn");
        m_tapOff = inputActions.FindAction("TapOff");

    }

    void Start()
    {
        //HideAllTexts();
    }


    void OnEnable()
    {

        m_position.performed += DragMove;
        m_touch.performed += TouchDown;

    }

    public void HideAllTexts()
    {
        Debug.Log("Hiding all texts");
        TextMeshPro[] texts = FindObjectsOfType<TextMeshPro>();
        foreach (TextMeshPro text in texts)
        {
            text.gameObject.SetActive(false);
        }
    }

    public void ShowAllTexts()
    {
        Debug.Log("Showing all texts");
        TextMeshPro[] texts = FindObjectsOfType<TextMeshPro>();
        foreach (TextMeshPro text in texts)
        {
            text.gameObject.SetActive(true);
        }
    }

    public void TouchDown(InputAction.CallbackContext context)
    {
        Debug.Log("Touch performed");
        HideAllTexts();
        Vector2 screenPos = Touchscreen.current.primaryTouch.position.value;
        Debug.Log("Touch at:" + screenPos);

        Ray ray = Camera.main.ScreenPointToRay(m_position.ReadValue<Vector2>());
        Debug.Log("Ray direction: " + ray.direction);
        if(Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity))
        {

            if (hit.collider.gameObject.CompareTag("Ateca"))
            {

                hit.collider.gameObject.GetComponentInChildren<TextMeshPro>().gameObject.SetActive(true);
                hit.collider.gameObject.GetComponentInChildren<MeshRenderer>().enabled = true;
            }
            //objetGrabbed = hit.collider.gameObject;
            

        }
        
        //Debug.Log("Position: " + position);
    }

    public void DragUp(InputAction.CallbackContext context)
    {
        if(objetGrabbed == null) return;
        
            
        objetGrabbed = null;
        
        //Vector2 position = m_position.ReadValue<Vector2>();
        //Debug.Log("Position: " + position);
    }

    public void DragMove(InputAction.CallbackContext context)
    {
        if(objetGrabbed == null) return;
        Ray ray = Camera.main.ScreenPointToRay(m_position.ReadValue<Vector2>());

        Plane plane = new Plane(Vector3.up, new Vector3(0, objetGrabbed.transform.position.y, 0));
        if(plane.Raycast(ray, out float distance))
        {
            Vector3 worldPosition = ray.GetPoint(distance);
            objetGrabbed.transform.position = new Vector3(worldPosition.x, objetGrabbed.transform.position.y, worldPosition.z);
        }
        //objetGrabbed.transform.position;
    }
    // Update is called once per frame
    void Update()
    {

        if(m_tapOn.WasPerformedThisFrame() && Ui.activeInHierarchy == false)
        {
            //Debug.Log("TapOn");
            DisplayMobileUi();
        }
        else if(m_tapOff.WasPerformedThisFrame() && Ui.activeInHierarchy == true)
        {
            UndisplayMobileUi();
        }
    }



    private void DisplayMobileUi()
    {
        Ui.SetActive(true);
    }
    private void UndisplayMobileUi()
    {
        Ui.SetActive(false);
    }
    



    public void Button()
    {
        Application.OpenURL("https://www.google.com/search?q=unity+open+url&oq=unity+open+url&gs_lcrp=EgZjaHJvbWUyBggAEEUYOTIKCAEQABgTGBYYHjIKCAIQABgTGBYYHjIKCAMQABgTGBYYHjIKCAQQABgTGBYYHjIKCAUQABgTGBYYHjIKCAYQABgTGBYYHjIKCAcQABgTGBYYHjIKCAgQABgTGBYYHjIKCAkQABgTGBYYHtIBCDYyNzlqMGo3qAIAsAIA&sourceid=chrome&ie=UTF-8");
    }
}
