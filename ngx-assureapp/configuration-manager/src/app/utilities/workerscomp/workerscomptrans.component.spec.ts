import { ComponentFixture, TestBed } from '@angular/core/testing';

import { WorkersCompTransComponent } from './workerscomptrans.component';

describe('workersCompTransComponent', () => {
  let component: WorkersCompTransComponent;
  let fixture: ComponentFixture<WorkersCompTransComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ WorkersCompTransComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(WorkersCompTransComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
