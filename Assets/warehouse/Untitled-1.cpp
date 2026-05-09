#include <stdio.h>
#include <stdlib.h>
#include <stdbool.h>

// Estrutura do nó da lista
typedef struct No { // Estrutura do nó
    int dado; // Dado armazenado no nó 
    struct No* anterior; // Ponteiro para o nó anterior na lista
    struct No* proximo; // Ponteiro para o próximo nó na lista
} No; // cria um alis "No" para "struct No"

// Estrutura da lista
typedef struct { // Estrutura da lista
    No* inicio; // Ponteiro para o primeiro nó da lista
    No* fim; // Ponteiro para o ultimo nó da lista
    int tamanho; // contador do numero de elementos na lista
} Lista; // alias "Lista" para "struct"

// Função para criar uma nova lista
Lista* criarLista() { // Função para criar uma nova lista
    Lista* lista = (Lista*)malloc(sizeof(Lista)); // Aloca memória para uma nova lista
    lista->inicio = NULL; // Inicializa o início da lista como NULL
    lista->fim = NULL; // Inicializa o fim da lista como NULL
    lista->tamanho = 0; // Inicializa o tamanho da lista como 0
    return lista; // Retorna o ponteiro para a lista criada
}

// 1. Inserir um novo elemento no início da lista
void inserirInicio(Lista* lista, int valor) { // Função para inserir um novo elemento no início da lista
    No* novo = (No*)malloc(sizeof(No)); // Aloca memória para o novo nó
    novo->dado = valor; // Atribui o valor ao novo nó
    novo->anterior = NULL; // Inicializa o ponteiro anterior como NULL (será o primeiro nó)
    novo->proximo = lista->inicio; // define 'proximo' como o atual início da lista
    
    if (lista->inicio != NULL) { // Se a lista não estiver vazia
        lista->inicio->anterior = novo; // atualiza o 'anterior' do antigo primeiro nó
    } else { // Se a lista estiver vazia
        lista->fim = novo; // atualiza o ponteiro 'fim' para o novo nó
    }
    
    lista->inicio = novo; // O início da lista aponta para o novo nó  //atualiza o 'inicio' da lista para o novo nó
    lista->tamanho++; // Incrementa o tamanho da lista
}

// 2. Inserir um novo elemento no fim da lista
void inserirFim(Lista* lista, int valor) { // Função para inserir um novo elemento no fim da lista
    No* novo = (No*)malloc(sizeof(No)); // Aloca memória para o novo nó
    novo->dado = valor; // Atribui o valor ao novo nó
    novo->proximo = NULL; // Inicializa o próximo como NULL (será o último nó)
    novo->anterior = lista->fim; // define 'anterior' como o atual fim da lista
    
    if (lista->fim != NULL) { // Se a lista não estiver vazia
        lista->fim->proximo = novo; // atualiza o 'proximo' do antigo último nó
    } else { // Se a lista estiver vazia
        lista->inicio = novo; // atualiza o ponteiro 'inicio' para o novo nó
    }
    
    lista->fim = novo; // atualiza o 'fim' da lista para o novo nó
    lista->tamanho++; // Incrementa o tamanho da lista
}

// 3. Inserir um novo elemento entre outros dois elementos
bool inserirEntre(Lista* lista, int valor, int posicao) { // Função para inserir um novo elemento entre outros dois elementos
    if (posicao < 1 || posicao > lista->tamanho + 1) { // Verifica se a posição é válida
        return false; // Se a posição não for válida, retorna false
    }
    
    if (posicao == 1) { // Se a posição for 1, insere no início
        inserirInicio(lista, valor); // Chama a função para inserir no início
        return true; // Retorna true
    }
    
    if (posicao == lista->tamanho + 1) { // Se a posição for igual ao tamanho + 1, insere no fim  //se for a posição após o ultimo elemento
        inserirFim(lista, valor); // Chama a função para inserir no fim
        return true; // Retorna true
    }
    
    No* atual = lista->inicio; // Inicializa o nó atual como o início da lista
    for (int i = 1; i < posicao; i++) { // Percorre a lista até a posição desejada
        atual = atual->proximo; // Avança para o próximo nó
    }
    // Cria um novo nó para inserir entre os dois nós
    No* novo = (No*)malloc(sizeof(No)); // Aloca memória para o novo nó
    novo->dado = valor; // Atribui o valor ao novo nó
    novo->anterior = atual->anterior; // O 'anterior' do novo nó aponta para o nó antes da posição
    novo->proximo = atual; // O 'próximo' do novo nó aponta para o nó atual da posição
    atual->anterior->proximo = novo; // atualiza o 'proximo' do nó anterior
    atual->anterior = novo; // atualiza o 'anterior' do nó atual
      
    lista->tamanho++; // Incrementa o tamanho da lista
    return true; // Retorna true
}

// 4. Editar um elemento da lista
bool editarElemento(Lista* lista, int posicao, int novoValor) { // Função para editar um elemento da lista
    if (posicao < 1 || posicao > lista->tamanho) { // Verifica se a posição é válida
        return false; // Se a posição não for válida, retorna false
    }
    
    No* atual = lista->inicio; // Inicializa o nó atual como o início da lista
    for (int i = 1; i < posicao; i++) { // Percorre a lista até a posição desejada
        atual = atual->proximo; // Avança para o próximo nó
    }
    
    atual->dado = novoValor; // Atribui o novo valor ao nó atual
    return true; // Retorna true
}

// 5. Excluir um elemento na lista
bool excluirElemento(Lista* lista, int posicao) { // Função para excluir um elemento da lista
    if (posicao < 1 || posicao > lista->tamanho) { // Verifica se a posição é válida
        return false; // Se a posição não for válida, retorna false
    }
    
    No* atual = lista->inicio; // Inicializa o nó atual como o início da lista
    
    if (posicao == 1) { // Se a posição for 1, exclui o primeiro nó
        lista->inicio = atual->proximo; // O início da lista aponta para o próximo nó
        if (lista->inicio != NULL) { // Se o próximo nó não for NULL
            lista->inicio->anterior = NULL; // O anterior do novo início aponta para NULL
        } else { // Se o próximo nó for NULL
            lista->fim = NULL; // O fim da lista também aponta para NULL
        }
    } else if (posicao == lista->tamanho) { // Se a posição for igual ao tamanho, exclui o último nó
        atual = lista->fim; // Inicializa o nó atual como o fim da lista
        lista->fim = atual->anterior; // O fim da lista aponta para o nó anterior
        lista->fim->proximo = NULL; // O próximo do novo fim aponta para NULL
    } else { // Se a posição estiver entre o início e o fim
        for (int i = 1; i < posicao; i++) { // Percorre a lista até a posição desejada
            atual = atual->proximo; // Avança para o próximo nó
        }
        atual->anterior->proximo = atual->proximo; // O próximo do nó anterior aponta para o próximo do nó atual
        atual->proximo->anterior = atual->anterior; // O anterior do próximo nó aponta para o anterior do nó atual
    }
    
    free(atual); // Libera a memória do nó atual
    lista->tamanho--; // Decrementa o tamanho da lista
    return true;    // Retorna true
}

// 6. Mostrar a lista do início para o fim
void mostrarInicioFim(Lista* lista) { // Função para mostrar a lista do início para o fim
    No* atual = lista->inicio;  // Inicializa o nó atual como o início da lista
    printf("Lista (início -> fim): "); // Imprime a lista do início para o fim
    while (atual != NULL) { // Enquanto o nó atual não for NULL
        printf("%d ", atual->dado); // Imprime o dado do nó atual
        atual = atual->proximo; // Avança para o próximo nó
    }
    printf("\n"); // Imprime uma nova linha
}

// 7. Mostrar a lista do fim para o início
void mostrarFimInicio(Lista* lista) { // Função para mostrar a lista do fim para o início
    No* atual = lista->fim; // Inicializa o nó atual como o fim da lista
    printf("Lista (fim -> início): "); // Imprime a lista do fim para o início
    while (atual != NULL) { // Enquanto o nó atual não for NULL
        printf("%d ", atual->dado); // Imprime o dado do nó atual
        atual = atual->anterior; // Avança para o nó anterior
    }
    printf("\n"); // Imprime uma nova linha
}

// Função para liberar a memória da lista
void liberarLista(Lista* lista) { // Função para liberar a memória da lista
    No* atual = lista->inicio; // Inicializa o nó atual como o início da lista
    while (atual != NULL) { // Enquanto o nó atual não for NULL
        No* temp = atual; // Armazena o nó atual em uma variável temporária
        atual = atual->proximo; // Avança para o próximo nó
        free(temp); // Libera a memória do nó temporário
    }
    free(lista); // Libera a memória da lista
}

// Menu interativo
void menu() { // Função para exibir o menu interativo
    Lista* lista = criarLista(); // Cria uma nova lista
    int opcao, valor, posicao, novoValor; // Variáveis para armazenar a opção do usuário, o valor a ser inserido, a posição e o novo valor
    
    do { // Loop para exibir o menu até que o usuário escolha sair
        printf("\nMenu:\n"); // Exibe o menu
        printf("1. Inserir no início\n"); // Opção para inserir no início
        printf("2. Inserir no fim\n"); // Opção para inserir no fim
        printf("3. Inserir entre elementos\n"); // Opção para inserir entre elementos
        printf("4. Editar elemento\n"); // Opção para editar um elemento
        printf("5. Excluir elemento\n"); // Opção para excluir um elemento
        printf("6. Mostrar do início ao fim\n"); // Opção para mostrar do início ao fim
        printf("7. Mostrar do fim ao início\n"); // Opção para mostrar do fim ao início
        printf("0. Sair\n"); // Opção para sair
        printf("Escolha uma opção: "); // Solicita ao usuário que escolha uma opção
        scanf("%d", &opcao); // Lê a opção escolhida pelo usuário
        
        switch (opcao) { // Verifica a opção escolhida
            case 1: // Inserir no início
                printf("Digite o valor a ser inserido: "); // Solicita o valor a ser inserido
                scanf("%d", &valor); // Lê o valor
                inserirInicio(lista, valor); // Chama a função para inserir no início
                break; // Caso 1
            case 2: // Inserir no fim
                printf("Digite o valor a ser inserido: "); // Solicita o valor a ser inserido
                scanf("%d", &valor); // Lê o valor
                inserirFim(lista, valor); // Chama a função para inserir no fim
                break;
            case 3: // Inserir entre elementos
                printf("Digite o valor a ser inserido: "); // Solicita o valor a ser inserido
                scanf("%d", &valor); // Lê o valor
                printf("Digite a posição: "); // Solicita a posição
                scanf("%d", &posicao); // Lê a posição
                if (!inserirEntre(lista, valor, posicao)) { // Chama a função para inserir entre elementos
                    printf("Posição inválida!\n"); // Se a posição for inválida, exibe mensagem de erro
                }
                break;
            case 4: // Editar elemento
                printf("Digite a posição do elemento a editar: "); // Solicita a posição do elemento a editar
                scanf("%d", &posicao); // Lê a posição
                printf("Digite o novo valor: "); // Solicita o novo valor
                scanf("%d", &novoValor); // Lê o novo valor
                if (!editarElemento(lista, posicao, novoValor)) { // Chama a função para editar o elemento
                    printf("Posição inválida!\n"); // Se a posição for inválida, exibe mensagem de erro
                }
                break;
            case 5: // Excluir elemento
                printf("Digite a posição do elemento a excluir: "); // Solicita a posição do elemento a excluir
                scanf("%d", &posicao); // Lê a posição
                if (!excluirElemento(lista, posicao)) { // Chama a função para excluir o elemento
                    printf("Posição inválida!\n"); // Se a posição for inválida, exibe mensagem de erro
                }
                break;
            case 6:
                mostrarInicioFim(lista); // Chama a função para mostrar do início ao fim
                break;
            case 7:
                mostrarFimInicio(lista); // Chama a função para mostrar do fim ao início
                break; // Exibe a lista do fim para o início
            case 0:
                printf("Encerrando...\n"); // Exibe mensagem de encerramento
                break;
            default:
                printf("Opção inválida!\n"); // Se a opção for inválida, exibe mensagem de erro
        }
    } while (opcao != 0); // Enquanto a opção não for 0
    
    liberarLista(lista); // Libera a memória da lista
}

int main() { // Função principal
    menu(); // Chama a função para exibir o menu
    return 0; // Retorna 0 para indicar que o programa foi executado com sucesso
}