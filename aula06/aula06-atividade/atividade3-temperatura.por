programa {
  funcao inicio() {
    inteiro n, i, acima
    real temperatura, soma, media

    soma = 0
    acima = 0 

    escreva("Quantas leituras serão feitas? ")
    leia(n)

    para (i = 1; i <= n; i++) {
      escreva("Digite a tempratura: ")
      leia(temperatura)

      soma = soma + temperatura

      se (temperatura > 26) {
        acima = acima + 1

      }
    }

   media = soma/n

   escreva("Media : ", media , "\n")
   escreva("Acima de 26: ", acima)
      
   }
  }
