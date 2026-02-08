export const environment = {
  production: false,
  apiUrl: 'https://localhost:44311',
  oauth: {
    clientId: 'test_client',
    clientSecret: 'test_secret',
    redirectUri: 'https://localhost:4200/callback',
    authorizationEndpoint: 'https://localhost:44311/connect/authorize',
    tokenEndpoint: 'https://localhost:44311/connect/token'
  }
};
