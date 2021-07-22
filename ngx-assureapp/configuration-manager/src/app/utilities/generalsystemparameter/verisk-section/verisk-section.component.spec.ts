import { ComponentFixture, TestBed } from '@angular/core/testing';

import { VeriskSectionComponent } from './verisk-section.component';

describe('VeriskSectionComponent', () => {
  let component: VeriskSectionComponent;
  let fixture: ComponentFixture<VeriskSectionComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ VeriskSectionComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(VeriskSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
