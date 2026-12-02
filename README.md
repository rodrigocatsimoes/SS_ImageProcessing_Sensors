# SS_ImageProcessing_Sensors

Trabalhos práticos de **Sistemas Sensoriais** (2024/2025), no Mestrado em Engenharia Eletrotécnica e de Computadores. O repositório reúne dois trabalhos: uma aplicação de processamento de imagem e projetos de aquisição de dados com microcontrolador, estes últimos da cadeira de Sistemas de Aquisição de Dados (SAD) do 2.º semestre.

## Ferramentas utilizadas

- **C# (Windows Forms)** e **Emgu CV** (wrapper de OpenCV para .NET) na aplicação de processamento de imagem.
- **C** e **MPLAB X** com o **MPLAB Code Configurator** (MCC) nos projetos do microcontrolador **PIC24FJ1024GB610**.
- Periféricos usados no microcontrolador: UART, ADC, Timer1 com interrupções e I2C.
- Comunicação I2C com um Arduino.

## O que foi feito

### Processamento de imagem (raiz do repositório)

Aplicação com interface gráfica para abrir, processar e guardar imagens, com função de desfazer. As operações estão implementadas em `ImageClass.cs`, a maioria a aceder diretamente aos píxeis da imagem em vez de usar funções prontas do OpenCV:

- Cor: negativo, escala de cinzentos, canal vermelho, brilho e contraste, histograma, saturação.
- Transformações geométricas: translação, rotação e zoom.
- Filtros: média (três variantes), filtro não uniforme com matriz configurável, mediana, Sobel, Roberts e diferenciação.
- Binarização: limiar fixo e método de Otsu, incluindo uma versão focada na cor vermelha.
- **Deteção de sinais de trânsito: etiquetagem de componentes ligados, extração do retângulo do sinal e separação dos dígitos.**

`ImageClassMenosGepeto.cs` é uma variante da mesma classe com diferenças na binarização por vermelho.

### Aquisição de dados com microcontrolador (`ProjetosSAD-main`)

- `treino_de_pernas.X`: exercício com Timer1 e interrupção que faz deslocar um LED aceso pela porta A.
- `Aula3_UART.X`: configuração de UART, ADC e I2C. Inclui leitura de sensores (potenciómetro e temperatura), envio de resultados em JSON pela porta série, processamento de comandos recebidos, controlo de LEDs e envio de mensagens por I2C para um Arduino.

O ficheiro `24-I2C 39702b.pdf` é documentação de apoio sobre o módulo I2C do microcontrolador.

## Notas

O estado do código é de trabalho em curso. Em `SinalReader` apenas está implementado um resultado de exemplo, e a deteção por níveis de dificuldade está comentada. A pasta `ProjetosSAD-main` contém ficheiros gerados pela compilação (`build/` e `dist/`), que normalmente não se versionam.
