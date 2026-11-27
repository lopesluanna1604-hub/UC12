programa {
  funcao inicio() {
    cadeia sensor
    real celsius, fahrenheit

    escreva("Nome do sensor: ")
    leia(sensor)

    escreva("Temperatura em Celsius: ")
    leia(celsius)

    fahrenheit = celsius*9/5 + 32 

    escreva(sensor, ":" ,fahrenheit, " F")
  }
}
