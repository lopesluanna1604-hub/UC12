programa {
  funcao inicio() {
    inteiro bateria, leituras

    leituras = 0

    escreva("Digite a carga inicial da bateria: ")
    leia(bateria)

    enquanto (bateria >= 7){

      bateria = bateria - 7
      leituras = leituras + 1

      escreva("Leitura: " ,leituras, "\n")
      escreva("Baterias restante: " ,bateria, "%")
    
    }
  }
}
