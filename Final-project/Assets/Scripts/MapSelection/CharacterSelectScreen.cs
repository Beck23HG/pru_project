using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CharacterSelectScreen : MonoBehaviour
{
    [SerializeField] GameObject selector;
    [SerializeField] GameObject player1Display;
    [SerializeField] GameObject player2Display;
    [SerializeField] GameObject[] characters; // Mảng chứa các nhân vật theo thứ tự từ trên xuống dưới
    [SerializeField] GameObject selectCharacterCanvas;
    [SerializeField] GameObject selectMapCanvas;
    [SerializeField] GameObject mainMenuCanvas;
    [SerializeField] GameObject confirmExitPanel;
    [SerializeField] GameObject selectedCharacters1;
    [SerializeField] GameObject selectedCharacters2;
    [SerializeField] AudioSource musicSource;
    public AudioClip Effect;
    public AudioClip Select;
    int currentIndex = 0;
    GameObject currentSlot;

    bool isMoving = false;
    bool player1Selected = false;
    GameObject player1Selection = null;
    GameObject player2Selection = null;

    void Start()
    {
        // Đặt nhân vật đầu tiên được chọn
        currentSlot = characters[currentIndex];
        selector.transform.position = currentSlot.transform.position;
    }

    void OnEnable()
    {
        ResetSelection(); // Reset lựa chọn mỗi khi canvas được kích hoạt lại
    }

    void Update()
    {
        float yAxis = Input.GetAxisRaw("Vertical");

        if (yAxis < 0) MoveSelector("down");
        else if (yAxis > 0) MoveSelector("up");

        if (Input.GetKeyDown(KeyCode.Space))
        {
            musicSource.clip = Select;
            musicSource.Play();
            SelectCharacter();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            OpenConfirmExitPanel();
        }
    }

    void MoveSelector(string direction)
    {
        musicSource.clip = Effect;
        musicSource.Play();
        if (isMoving == false)
        {
            isMoving = true;

            do
            {
                if (direction == "down")
                {
                    // Di chuyển xuống, nếu quá danh sách thì quay lại đầu
                    currentIndex = (currentIndex + 1) % characters.Length;
                }
                else if (direction == "up")
                {
                    // Di chuyển lên, nếu quá đầu danh sách thì quay lại cuối
                    currentIndex = (currentIndex - 1 + characters.Length) % characters.Length;
                }

                currentSlot = characters[currentIndex];

            } while (player1Selection == currentSlot); // Bỏ qua nhân vật đã chọn bởi người chơi 1

            selector.transform.position = currentSlot.transform.position;
            UpdateDisplay();
            Invoke("ResetMoving", 0.2f);
        }
    }

    void UpdateDisplay()
    {
        Image thumbnailImage = currentSlot.transform.Find("Thumbnail").GetComponent<Image>();

        if (thumbnailImage != null)
        {
            if (!player1Selected)
            {
                player1Display.GetComponent<Image>().sprite = thumbnailImage.sprite;
                player1Display.SetActive(true);
            }
            else
            {
                player2Display.GetComponent<Image>().sprite = thumbnailImage.sprite;
                player2Display.SetActive(true);
            }
        }
        else
        {
            Debug.LogWarning("Không tìm thấy Image trong các đối tượng con của " + currentSlot.name);
        }
    }

    void SelectCharacter()
    {
        Image thumbnailImage = currentSlot.transform.Find("Thumbnail").GetComponent<Image>();

        if (thumbnailImage != null)
        {
            if (!player1Selected)
            {
                player1Selection = currentSlot;
                player1Display.GetComponent<Image>().sprite = thumbnailImage.sprite;
                GameObject selectedCharacterPrefab = currentSlot.GetComponent<CharacterSelection>().characterPrefabs;
                IMovement characterController = selectedCharacterPrefab.GetComponent<IMovement>();
                characterController.SetMovement("Player1");
                CharacterManager.SelectedCharacter1 = selectedCharacterPrefab;

                player1Selected = true;
            }
            else if (player1Selected && player2Selection == null && currentSlot != player1Selection)
            {
                // Chỉ cho phép người chơi 2 chọn nếu nhân vật không phải là của người chơi 1
                player2Selection = currentSlot;
                player2Display.GetComponent<Image>().sprite = thumbnailImage.sprite;
                GameObject selectedCharacterPrefab = currentSlot.GetComponent<CharacterSelection>().characterPrefabs;
                IMovement characterController = selectedCharacterPrefab.GetComponent<IMovement>();
                characterController.SetMovement("Player2");
                CharacterManager.SelectedCharacter2 = selectedCharacterPrefab;
                TransitionToSelectMap();
            }
        }
        else
        {
            Debug.LogWarning("Không tìm thấy Image trên đối tượng `thumbnail` của " + currentSlot.name);
        }
    }

    public void ResetSelection()
    {
        player1Selected = false;
        player1Selection = null;
        player2Selection = null;

        if (player1Display != null)
        {
            player1Display.GetComponent<Image>().sprite = null;
            player1Display.SetActive(false);
        }

        if (player2Display != null)
        {
            player2Display.GetComponent<Image>().sprite = null;
            player2Display.SetActive(false);
        }

        currentIndex = 0;
        currentSlot = characters[currentIndex];
        selector.transform.position = currentSlot.transform.position;
    }

    void TransitionToSelectMap()
    {
        selectCharacterCanvas.SetActive(false);
        selectMapCanvas.SetActive(true);
    }

    void OpenConfirmExitPanel()
    {
        confirmExitPanel.SetActive(true);
    }

    public void OnConfirmExitYes()
    {
        confirmExitPanel.SetActive(false);
        selectCharacterCanvas.SetActive(false);
        mainMenuCanvas.SetActive(true);
    }

    public void OnConfirmExitNo()
    {
        confirmExitPanel.SetActive(false);
    }

    void ResetMoving()
    {
        isMoving = false;
    }
}
