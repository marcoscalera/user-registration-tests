import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { UserService } from './user.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="container">
      <h2>Cadastro de Usuário</h2>
      
      <div *ngIf="successMessage" class="alert success" data-testid="success-msg">
        {{ successMessage }}
      </div>
      <div *ngIf="errorMessage" class="alert error" data-testid="error-msg">
        {{ errorMessage }}
      </div>

      <form #userForm="ngForm" (ngSubmit)="onSubmit(userForm)">
        
        <div class="form-group">
          <label>Nome:</label>
          <input 
            type="text" 
            [(ngModel)]="user.name" 
            name="name" 
            placeholder="Digite o nome" 
            required 
            minlength="3" 
            maxlength="50"
            #name="ngModel" 
            data-testid="input-name"
            [class.invalid]="name.invalid && (name.dirty || name.touched)"
          >
          <div *ngIf="name.invalid && (name.dirty || name.touched)" class="field-error">
            <small *ngIf="name.errors?.['required']">Nome é obrigatório.</small>
            <small *ngIf="name.errors?.['minlength']">Mínimo de 3 caracteres.</small>
          </div>
        </div>

        <div class="form-group">
          <label>Email:</label>
          <input 
            type="email" 
            [(ngModel)]="user.email" 
            name="email" 
            placeholder="Digite o email" 
            required 
            email
            #email="ngModel"
            data-testid="input-email"
            [class.invalid]="email.invalid && (email.dirty || email.touched)"
          >
          <div *ngIf="email.invalid && (email.dirty || email.touched)" class="field-error">
            <small *ngIf="email.errors?.['required']">Email é obrigatório.</small>
            <small *ngIf="email.errors?.['email']">Email inválido.</small>
          </div>
        </div>

        <button type="submit" [disabled]="userForm.invalid" data-testid="btn-submit">Cadastrar</button>
      </form>
    </div>
  `,
  styles: [`
    .container { padding: 20px; font-family: sans-serif; max-width: 400px; }
    .form-group { margin-bottom: 15px; }
    input { padding: 8px; width: 100%; box-sizing: border-box; border: 1px solid #ccc; border-radius: 4px; }
    
    input.invalid { border-color: red; background-color: #fff0f0; }
    .field-error { color: red; font-size: 12px; margin-top: 5px; }

    button { padding: 10px 20px; background: #007bff; color: white; border: none; cursor: pointer; border-radius: 4px; }
    button:hover { background: #0056b3; }
    button:disabled { background: #ccc; cursor: not-allowed; }

    .alert { padding: 10px; margin-bottom: 15px; border-radius: 4px; }
    .success { background-color: #d4edda; color: #155724; }
    .error { background-color: #f8d7da; color: #721c24; }
  `]
})
export class AppComponent {
  user = { name: '', email: '' };
  successMessage = '';
  errorMessage = '';

  constructor(private userService: UserService) {}

  onSubmit(form: any) {
    if (form.invalid) return; 

    this.successMessage = '';
    this.errorMessage = '';

    this.userService.register(this.user).subscribe({
      next: () => {
        this.successMessage = 'Usuário cadastrado com sucesso!';
        this.user = { name: '', email: '' };
        form.resetForm(); 
      },
      error: (err) => {
        this.errorMessage = err.error?.error || 'Erro ao conectar com o servidor.';
      }
    });
  }
}