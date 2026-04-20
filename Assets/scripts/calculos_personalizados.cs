using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class calculos_personalizados : MonoBehaviour
{
    public TMP_InputField input_num1;
    public TMP_InputField input_num2;
    public TextMeshProUGUI txt_por;
    public TextMeshProUGUI txt_dividido;
    public TextMeshProUGUI txt_mas;
    public TextMeshProUGUI txt_menos;
    // Start is called before the first frame update
    void Start()
    {
    txt_dividido.gameObject.SetActive(false);
    txt_mas.gameObject.SetActive(false);
    txt_menos.gameObject.SetActive(false);
    txt_por.gameObject.SetActive(false);
    }
 public void resultados(){
    txt_dividido.text= "El resultado de la división entre  " + input_num1.text + " y " + input_num2.text + " es: " + (float.Parse(input_num1.text) /float.Parse(input_num2.text)).ToString();
    txt_por.text= "El resultado de la multiplicacion entre  " + input_num1.text + " y " + input_num2.text + " es: " + (float.Parse(input_num1.text) *float.Parse(input_num2.text)).ToString();
    txt_mas.text= "El resultado de la suma entre  " + input_num1.text + " y " + input_num2.text + " es: " + (float.Parse(input_num1.text) +float.Parse(input_num2.text)).ToString();
    txt_menos.text= "El resultado de la resta entre  " + input_num1.text + " y " + input_num2.text + " es: " + (float.Parse(input_num1.text) -float.Parse(input_num2.text)).ToString();
    txt_dividido.gameObject.SetActive(true);
    txt_por.gameObject.SetActive(true);
    txt_mas.gameObject.SetActive(true);
    txt_menos.gameObject.SetActive(true);

 }
}
