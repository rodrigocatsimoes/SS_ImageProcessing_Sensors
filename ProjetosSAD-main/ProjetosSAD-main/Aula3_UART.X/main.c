
/* 
 * File:   main.c
 * Author: julito
 *
 * Created on April 15, 2025, 11:31 AM
*/

#include "device_functions.h"

int main(int argc, char** argv) {
	int value;
    char str[200];
/*
    int freqSample = 1;
    int nSample = 5;
    int warningValue = 5;
	
    ANSA = 1;
    TRISA = 0;
    LATA = 0b00000000;
	
    setupTimer1(PR1);
*/  
    setupUART1();
    setupChannels();
    setupADC();
    I2C1_Init();
    
    //TRISAbits.TRISA5 = 1;  // Set RA5 as input
   
    //setupTimer2();
    writeString("=============================================================\n       WILKOMMEN AUS GRUN HOREN - DEUTSCHE BURGENWERK   \n  ENNTWICKELT VON  ROMAO, JULIO LOPES E RODRIGO SIMOES\n==============================================================\n"    );
    while(1) {
		/*****************************
		IN?CIO
		*****************************/
         
        /*
		receiveInput(&str);
		checkWarningValue();
        for (volatile long i = 0; i < 10000; i++);
        */
        
        printf("Sending a hello world\n");
        I2C1_SendToArduino("Hello Arduino!\n");
        for (volatile long i = 0; i < 300000; i++);

    }
    return (1);
}