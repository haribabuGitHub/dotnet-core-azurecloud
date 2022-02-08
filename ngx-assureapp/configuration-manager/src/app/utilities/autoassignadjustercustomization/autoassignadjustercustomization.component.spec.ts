import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AutoassignadjustercustomizationComponent } from './autoassignadjustercustomization.component';

describe('AutoassignadjustercustomizationComponent', () => {
  let component: AutoassignadjustercustomizationComponent;
  let fixture: ComponentFixture<AutoassignadjustercustomizationComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ AutoassignadjustercustomizationComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(AutoassignadjustercustomizationComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
