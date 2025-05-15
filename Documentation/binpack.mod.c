//**********************
// INCLUDED HEADER FILES
//**********************

#include <time.h>
#include <stdio.h>
#include <string.h>
#include <stdlib.h>
#include <malloc.h>
#include <conio.h>
#include "binpack.h"

//********************************************************
// MAIN PROGRAM
//********************************************************

int main(int argc, char *argv[]) 
{ 
  ProgramState state;
  SolutionData solution;
  PalletDims pallet;
  PackingState packstate;
  LayerData layerdata;
  IOData iodata;

  if (argc == 1)
  {
    printf("(ASSUMED TO HAVE '.TXT' EXTENSION; UP TO 8 CHARACTERS LONG)\n");
    printf ("PLEASE ENTER THE NAME OF THE INPUT FILE :"); 
    scanf ("%s", iodata.filename);
  }
  else 
  {
    printf("%s", argv[1]);
    strcpy(iodata.filename, argv[1]);
  } 
  
  initialize(&state, &solution, &pallet, &packstate, &iodata);
  time(&solution.start);
  printf("\nPRESS Q TO QUIT AT ANYTIME AND WAIT\n\n"); 
  execiterations(&state, &solution, &pallet, &layerdata, &packstate);
  time(&solution.finish);
  report(&state, &solution, &pallet, &layerdata, &packstate, &iodata);
  getch();
  return 0;
}
