export const environment = {
  production: true,
  apiUrl: 'https://localhost:44311',
  oauth: {
    clientId: 'test_client',
    clientSecret: 'test_secret',
    redirectUri: 'https://localhost:4200/callback',
    authorizationEndpoint: 'https://localhost:44311/connect/authorize',
    tokenEndpoint: '/api/connect/token'
  }
};
