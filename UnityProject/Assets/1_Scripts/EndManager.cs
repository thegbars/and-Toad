using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections;
public class EndManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject frame1cam;
    public GameObject frame2cam;
    public GameObject frame3cam;
    public GameObject frame4cam;
    public GameObject frame5cam;
    public GameObject frame6cam;
    public GameObject frame7cam;
    public GameObject frame8cam;
    public GameObject flowerParent;


    private void Start()
    {
        // For each flower collected, set the corresponding flower to active, else set it to inactive
        for (int i = 0; i < 7; i++)
        {
            GameObject flower = flowerParent.transform.GetChild(i).gameObject;
            bool isCollected = FlowerManager.instance.collectedFlowers[i];

            flower.SetActive(isCollected);
        }

        StartCoroutine(FrameOne());
    }
    private IEnumerator FrameOne()
    {
        yield return new WaitForSeconds(5f);
        StartCoroutine(FrameTwo());
    }
    private IEnumerator FrameTwo()
    {
        frame2cam.SetActive(true);
        frame1cam.SetActive(false);
        yield return new WaitForSeconds(5f);
        StartCoroutine(FrameThree());
    }
    private IEnumerator FrameThree()
    {
        frame3cam.SetActive(true);
        frame2cam.SetActive(false);
        yield return new WaitForSeconds(5f);
        StartCoroutine(FrameFour());
    }
    private IEnumerator FrameFour()
    {
        frame4cam.SetActive(true);
        frame3cam.SetActive(false);
        yield return new WaitForSeconds(5f);
        StartCoroutine(FrameFive());
    }
    private IEnumerator FrameFive()
    {
        frame5cam.SetActive(true);
        frame4cam.SetActive(false);
        yield return new WaitForSeconds(5f);
        StartCoroutine(FrameSix());
    }
    private IEnumerator FrameSix()
    {

        frame6cam.SetActive(true);
        frame5cam.SetActive(false);
        if(FlowerManager.instance.collectedFlowerCount == 7) AudioManager.instance.PlaySound("yay");
        yield return new WaitForSeconds(5f);
        StartCoroutine(FrameSeven());
    }
    private IEnumerator FrameSeven()
    {
        frame7cam.SetActive(true);
        frame6cam.SetActive(false);
        yield return new WaitForSeconds(5f);
        StartCoroutine(FrameEight());
    }
    private IEnumerator FrameEight()
    {
        frame8cam.SetActive(true);
        frame7cam.SetActive(false);
        yield return new WaitForSeconds(5f);
    }





}
