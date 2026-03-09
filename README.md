# 🚗 SACRP - Sistema de Automação e Controle de Registro de Placas

O **SACRP** é um sistema de monitoramento e controle de acesso veicular baseado em reconhecimento automático de placas (ALPR). Desenvolvido em C# (.NET), o sistema integra processamento de imagem em tempo real, busca em banco de dados e controle de hardware (cancela) para automatizar a entrada e saída de veículos em ambientes controlados.

---

## 🚀 Funcionalidades Principais

- **Monitoramento em Tempo Real**: Conexão com câmeras IP via protocolo RTSP para captura de vídeo contínua.
- **Reconhecimento de Placas (ALPR)**: Utilização da biblioteca **OpenALPR** para detecção e leitura de caracteres de placas brasileiras.
- **Integração com Banco de Dados**: Consulta automática em base de dados Access (`veiculos.accdb`) para validar se o veículo está cadastrado.
- **Controle de Acesso**: Lógica de abertura de cancela para veículos permitidos e registro de logs para acessos negados.
- **Histórico Fotográfico**: Captura e armazenamento automático de fotos de todos os veículos que passam pelo sistema.
- **Gestão de Cadastros**: Interface dedicada para inclusão e edição de veículos e proprietários autorizados.

---

## 🛠️ Tecnologias Utilizadas

- **Linguagem**: C# (.NET Framework)
- **Processamento de Imagem**: 
  - **Emgu CV**: Wrapper .NET para OpenCV, utilizado para captura e manipulação de frames.
  - **OpenALPR**: Motor de reconhecimento de placas.
- **Banco de Dados**: Microsoft Access (via OLEDB).
- **Interface**: Windows Forms (WinForms).

---

## 🔧 Correções e Melhorias Realizadas

Durante a análise técnica, foram identificados e corrigidos os seguintes pontos para garantir a estabilidade do sistema:

1. **Compatibilidade de Banco de Dados**:
   - Atualizado o provedor OLEDB de `16.0` para `12.0`, garantindo maior compatibilidade com diferentes versões do Microsoft Access Runtime.
2. **Robustez no Processamento de Placas**:
   - Adicionada verificação de comprimento de string para evitar erros de `IndexOutOfRangeException` ao processar leituras parciais de placas.
   - Implementada normalização de caracteres (ex: substituir 'O' por '0' em números e vice-versa em letras) para mitigar erros comuns de OCR.
3. **Otimização da Busca**:
   - Substituído o loop de busca ineficiente por uma iteração direta no `DataGridView` com tratamento de valores nulos, evitando travamentos.
4. **Gerenciamento de Threads**:
   - Melhorado o controle de encerramento de threads e liberação de recursos da câmera para evitar que o processo continue rodando após fechar a janela.
5. **Interface e Feedback**:
   - Adicionado o uso de `Invoke` para atualizações de UI a partir de threads secundárias, prevenindo exceções de acesso cross-thread.

---

## 📦 Como Configurar

### **Pré-requisitos**
- Visual Studio 2017 ou superior.
- Microsoft Access Database Engine 2010 (ou superior) instalado.
- Bibliotecas nativas do OpenCV e OpenALPR (incluídas na pasta `bin`).

### **Passos para Execução**
1. Abra a solução `SACRP.sln` no Visual Studio.
2. Certifique-se de que a plataforma de build está definida como **x64** (necessário para as DLLs nativas).
3. Verifique se o arquivo `veiculos.accdb` está na pasta de execução (`bin/x64/Release`).
4. Configure o endereço RTSP da sua câmera no arquivo `Form1.cs` ou utilize o modo `debug` com um arquivo de vídeo local.

---

## 📂 Estrutura de Pastas

- `SACRP/`: Código-fonte do projeto.
- `bin/x64/Release/runtime_data/`: Arquivos de configuração e treinamento do OpenALPR (essencial para o funcionamento).
- `acessos_images/`: Pasta onde o sistema salva as fotos dos veículos detectados.
- `veiculos.accdb`: Base de dados de veículos cadastrados.

---

**Desenvolvido para automação de segurança e controle de fluxo veicular.**
