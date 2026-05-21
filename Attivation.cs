using System;
using System.IO;
private int FEATURES = 5;
private decimal THRESHOLD = 0.5;

// Funzione di attivazione (step)
int activation(float x) 
{
    if (x > THRESHOLD) return 1; 
    else return 0;
}

// Carica pesi e bias da file
int carica_pesi(const char *filename, float weights[], float *bias) {
    FILE *file = fopen(filename, "r");
    if (file == NULL) {
        printf("Errore: file %s non trovato!\n", filename);
        return 0;
    }

    for (int i = 0; i < FEATURES; i++) {
        if (fscanf(file, "Peso %*d: %f\n", &weights[i]) != 1) {
            printf("Errore nella lettura del peso %d\n", i);
            fclose(file);
            return 0;
        }
    }

    if (fscanf(file, "Bias: %f", bias) != 1) {
        printf("Errore nella lettura del bias\n");
        fclose(file);
        return 0;
    }

    fclose(file);
    return 1;
}

int carica_pesi()
    {
        // Open sample.txt for reading using StreamReader
        using (StreamReader sr = new StreamReader("pesi.txt"))
        {
            string line;
            
            // Read file line by line until end of file
            while ((line = sr.ReadLine()) != null)
            {
             for (int i = 0; i < FEATURES; i++) {
            if (fscanf(file, "Peso %*d: %f\n", &weights[i]) != 1) {
            return 0;
        }
    }

    if (fscanf(file, "Bias: %f", bias) != 1) {
        printf("Errore nella lettura del bias\n");
        fclose(file);
        return 0;
    }

    fclose(file);
    return 1;   
            }
        }
    }

decimal Peso1 = 0.7;
decimal Peso2 = 0.6;
decimal Peso3 = 0.5;
decimal Peso4 = 0.3;
decimal Peso5 = 0.4;
decimal Bias = 0.0;

// Funzione di previsione
int prevedi(float weights[], float bias, int input[]) {
    float somma = bias;
    for (int i = 0; i < FEATURES; i++) {
        somma += input[i] * weights[i];
    }
    return activation(somma);
}