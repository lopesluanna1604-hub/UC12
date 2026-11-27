programa {
  funcao inicio() {
    inteiro celsius
    real fahrenheit

    para (celsius = 0; celsius <= 100; celsius = celsius + 10) {

      fahrenheit = celsius*9/5 + 32

      escreva(celsius, "c = ", fahrenheit, "F/n")


    }
  }
}
