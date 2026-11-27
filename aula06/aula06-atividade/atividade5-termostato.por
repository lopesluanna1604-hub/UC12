programa {
  funcao inicio() {
    real temperatura
    inteiro total

    total = 0

    escreva("Digite a temperatura (0 para sair): ")
    leia(temperatura)

    enquanto (temperatura != 0) {

      se (temperatura > 26) {
        escreva("Quente\n")

      }
      senao se (temperatura < 18) {
        escreva("Frio\n")

      }
      senao {
        escreva("Confortavel\n")

      }

      total = total + 1

      escreva("Digite outra temperatura (0 para sair): ")
      leia(temperatura)

    }

    escreva("Total de leitura validas: " , total)
  }
}
