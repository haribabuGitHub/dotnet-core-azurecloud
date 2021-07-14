import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { GeneralsectionComponent } from './generalsection.component';

describe('GeneralsectionComponent', () => {
  let component: GeneralsectionComponent;
  let fixture: ComponentFixture<GeneralsectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ GeneralsectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(GeneralsectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
