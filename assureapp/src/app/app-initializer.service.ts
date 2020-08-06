import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { ConfigurationsetupService, RequiredFormat } from 'assureclaims-common';
@Injectable({
  providedIn: 'root'
})
export class AppInitializer {
  rmaConfig: any = {};
  constructor(private http: HttpClient, private configService: ConfigurationsetupService) {

  }
  loadConfig() {
    return this.http
      .get('../config.json')
      .toPromise()
      .then((data: any) => {
        this.configService.config({
          SERVER: { RMASERVER: data.RMASERVER, CLAIMSROOTURI: data.RMASERVER },
          TIMEOUT: '90',
          AUTHENTICATIONKEY: '',
          HELPLINK: '',
          REQUIRED: RequiredFormat.STAR
        });
      })
      .catch((err: any) => {
        this.configService.config({
          SERVER: {
            CLAIMSERVER: 'https://localhost:44328',
            CODESERVER: 'https://localhost:44328',
            RESOURCESERVER: 'https://localhost:44337',
            UTITILTYSERVER: 'https://localhost:44337',
            ENTITYSERVER: 'http://localhost:62164',
            RMASERVER: 'http://localhost'
          },
          TIMEOUT: '90',
          AUTHENTICATIONKEY: `a1WuztmA0oJKzv3N2JNvbWUBalcZ6/pIXWSNY+Ie7evkH
          ea089/pUH3xO6P6PXFH1pq3tituSAHYT6jlLCn8ELh59OxNmT8wwLeABoUq3dx9CVPEK3YcXUWGWZFM0cWtdUo9UuhpxrJzIQkOy2nJeKzjCqBFZKcFIjgR59rSTXs=`,
          HELPLINK: '',
          REQUIRED: RequiredFormat.BORDER
        });
        console.log('Error', err);
      });
  }
}
