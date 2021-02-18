import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { GeneralsystemparameterComponent } from './generalsystemparameter.component';

describe('GeneralsystemparameterComponent', () => {
  let component: GeneralsystemparameterComponent;
  let fixture: ComponentFixture<GeneralsystemparameterComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ GeneralsystemparameterComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(GeneralsystemparameterComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
