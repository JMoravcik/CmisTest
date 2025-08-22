import { Component, signal } from '@angular/core';
import { BackendLinker } from './services/backendLinker';
import { Validators, FormBuilder, FormGroup } from '@angular/forms';
import { CrosswordData } from './models/crosswordData';
import { SolvedCrosswordData } from './models/solvedCrosswordData';

@Component({
  selector: 'app-root',
  templateUrl: './app.html',
  standalone: false,
  styleUrl: './app.css',
})
export class App {
  protected readonly title = signal('CmisTest.WebApp');
  crosswordForm: FormGroup;
  crosswordData: CrosswordData | null = null;
  solvedCrosswordData: SolvedCrosswordData | null = null;

  constructor(private backendLinker: BackendLinker, private fb: FormBuilder) {
    this.crosswordForm = this.fb.group({
      columns: [5, [Validators.required, Validators.min(1)]],
      rows: [5, [Validators.required, Validators.min(1)]],
      matrix: ['', Validators.required],
      wordsText: ['', Validators.required]
    });
  }


  async onSubmit() {
    this.solvedCrosswordData = null;
    if (this.crosswordForm.valid) {
      var { columns, rows, matrix, wordsText } = this.crosswordForm.value;
      matrix = this.normalizeCzechStringWithComma(matrix);
      var symbols:string[] = matrix.split(',');

      if (symbols.length !== columns * rows) {
        alert(`Chyba: Množství symbolů neodpovídá počtu polí. počet symbolů = ${symbols.length}, počet polí ${columns * rows}`);
        return;
      }

      var crosswordMatrix: string[][] = Array.from({ length: rows }, (_, rowIndex) =>
        Array.from({ length: columns }, (_, columnIndex) => {
          const index = rowIndex * columns + columnIndex;
          return symbols[index];
        })
      );

      wordsText = this.normalizeCzechStringWithComma(wordsText);
      var words: string[] = wordsText.split(',');

      this.crosswordData = {
        columns,
        rows,
        crosswordMatrix,
        words
      };

      console.log('Odesílám data:', this.crosswordData);
      this.backendLinker.solve(this.crosswordData)
        .subscribe(solvedCrossword => {
          console.log('Vyřešená křížovka:', solvedCrossword);
          this.solvedCrosswordData = solvedCrossword;
        });
    }
  }

  isOnlyCzechUppercase(str: string): boolean {
    const regex = /^[A-ŽÁČĎÉĚÍŇÓŘŠŤÚŮÝŽ]+$/u;
    return regex.test(str);
  }

  normalizeCzechStringWithComma(input: string): string {
    const upper = input.toUpperCase();
    const allowed = /[A-ZÁČĎÉĚÍŇÓŘŠŤÚŮÝŽ,]/g;

    return (upper.match(allowed) || []).join('');
  }
}
