import { test, expect } from '@playwright/test';

test.describe('Fluxo de Cadastro de Usuário', () => {

  test.beforeEach(async ({ page }) => {
    await page.goto('http://localhost:4200');
  });

  test('Cenário 1: Deve cadastrar um usuário com sucesso (Caminho Feliz)', async ({ page }) => {
    await page.getByTestId('input-name').fill('Marcos Playwright');
    await page.getByTestId('input-email').fill('playwright@teste.com');

    const botao = page.getByTestId('btn-submit');
    await expect(botao).toBeEnabled();
    await botao.click();

    const mensagem = page.getByTestId('success-msg');
    await expect(mensagem).toBeVisible();
    await expect(mensagem).toHaveText('Usuário cadastrado com sucesso!');
  });

  test('Cenário 2: Deve bloquear o cadastro se o nome for curto (Validação Frontend)', async ({ page }) => {
    const inputName = page.getByTestId('input-name');
    await inputName.fill('Oi');
    
    await inputName.blur(); 

    await page.getByTestId('input-email').fill('teste@valido.com');
    
    const botao = page.getByTestId('btn-submit');
    await expect(botao).toBeDisabled();

    const erroLocal = page.locator('text=Mínimo de 3 caracteres');
    await expect(erroLocal).toBeVisible();

  });

  test('Cenário 3: Deve bloquear o cadastro se o email for inválido', async ({ page }) => {
    await page.getByTestId('input-name').fill('Nome Correto');
    
    const inputEmail = page.getByTestId('input-email');
    await inputEmail.fill('email-sem-arroba');
    await inputEmail.blur();

    await expect(page.getByTestId('btn-submit')).toBeDisabled();
    
    await expect(page.locator('text=Email inválido')).toBeVisible();
  });

});