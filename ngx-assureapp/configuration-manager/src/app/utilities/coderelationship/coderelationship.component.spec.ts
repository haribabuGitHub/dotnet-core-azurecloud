import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { CoderelationshipComponent } from './coderelationship.component';

describe('CoderelationshipComponent', () => {
  let component: CoderelationshipComponent;
  let fixture: ComponentFixture<CoderelationshipComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ CoderelationshipComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(CoderelationshipComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
