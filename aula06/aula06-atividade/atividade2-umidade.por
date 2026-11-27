programa {
  funcao inicio() {
   real umidade

   escreva("Digite a umidade do ar: ") 
   leia(umidade)

   se (umidade < 30) {
    escreva("Ar seco")

   }
   senao se (umidade <= 60){
    escreva("Umidade ideal")

   }
   senao se (umidade <= 75) {
    escreva("Ar umido")

   }
  }
}
