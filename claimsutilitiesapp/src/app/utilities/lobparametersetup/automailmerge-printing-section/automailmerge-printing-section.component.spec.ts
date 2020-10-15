import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import {AutomailmergePrintingSectionComponent } from './automailmerge-printing-section.component';

describe('AutomailmergePrintingSectionComponent', () => {
  let component:AutomailmergePrintingSectionComponent;
  let fixture: ComponentFixture<AutomailmergePrintingSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [AutomailmergePrintingSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(AutomailmergePrintingSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
