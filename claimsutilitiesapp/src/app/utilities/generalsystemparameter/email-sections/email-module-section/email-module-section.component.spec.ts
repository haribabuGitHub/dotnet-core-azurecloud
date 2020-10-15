import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { EmailModuleSectionComponent } from './email-module-section.component';

describe('EmailModuleSectionComponent', () => {
  let component: EmailModuleSectionComponent;
  let fixture: ComponentFixture<EmailModuleSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ EmailModuleSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(EmailModuleSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
