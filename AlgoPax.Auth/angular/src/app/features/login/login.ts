import { Component, inject } from '@angular/core';
import { AccountClient, AuthorizeClient, LoginCommand, ResultOfLoginOutputDto } from '../../shared/service-proxies/service-proxies';

@Component({
  selector: 'app-login',
  imports: [],
  templateUrl: './login.html',
  styleUrls: ['./login.scss'],
})
export class Login {
  private readonly _accountClient = inject(AccountClient);

  public login(): void {
    const input = new LoginCommand({
      email: 'test@test.de',
      password: 'Testtest.de123'
    });

    this._accountClient.login(input).subscribe(({
      next: (result: ResultOfLoginOutputDto) => {
        console.log('Login erfolgreich:', result);
      },
      error: (error) => {
        console.error('Login fehlgeschlagen:', error);
      }
    }));
  }
}
