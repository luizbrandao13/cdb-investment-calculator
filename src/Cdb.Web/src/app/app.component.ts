import { CurrencyPipe, DecimalPipe } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterOutlet } from '@angular/router';
import { CdbCalculateResult } from './services/cdb-api.model';
import { CdbService } from './services/cdb.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, FormsModule, CurrencyPipe, DecimalPipe],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
  initialValue: number | null = null;
  months = 2;
  result: CdbCalculateResult | null = null;
  errors: string[] = [];
  loading = false;

  constructor(private cdb: CdbService) {}

  calculate(): void {
    this.result = null;
    this.errors = [];
    const vi = this.initialValue ?? 0;
    if (vi <= 0 || this.months < 2) {
      this.errors.push('Valor inicial deve ser positivo e prazo maior que 1 mês.');
      return;
    }
    this.loading = true;
    this.cdb
      .calculate({ initialValue: vi, months: this.months })
      .subscribe({
        next: (res) => {
          this.loading = false;
          if (res.success && res.result) {
            this.result = res.result;
          } else if (res.errors?.length) {
            this.errors = res.errors.map((e) => e.message);
          }
        },
        error: (err) => {
          this.loading = false;
          const body = err?.error;
          if (body?.errors?.length) {
            this.errors = body.errors.map((e: { message: string }) => e.message);
          } else {
            this.errors.push(err?.message ?? 'Erro ao chamar a API.');
          }
        }
      });
  }
}
