/* tslint:disable:no-unused-variable */
import { async, ComponentFixture, TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { DebugElement } from '@angular/core';

import { IframerComponent } from './iframer.component';

describe('IframerComponent', () => {
  let component: IframerComponent;
  let fixture: ComponentFixture<IframerComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ IframerComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(IframerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
