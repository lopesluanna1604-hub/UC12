programa {
  funcao inicio() {
    inteiro numero
    escreva("numero (0 sai do sistema): ")
    leia(numero)

    enquanto (numero !=0) {
      escreva("voce digitou " ,numero, "\n")
      escreva("numero (0 sai do sistema): ")
      leia(numero)
    }
    escreva("fim")
  }
}
