using UnityEngine;

public class flashlight : MonoBehaviour
{
   [SerializeField]
   private Light flashLight;

   [SerializeField]
   private AudioClip fah;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
                if (Input.GetKeyDown(KeyCode.Mouse0))
        {
                flashLight.enabled=!flashLight.enabled;
              GetComponent<AudioSource>().PlayOneShot(fah,4f);

        }
    }
}
